using Google.GenAI;
using RutaSeguraRD.Models;

namespace RutaSeguraRD.Services;

public class GeminiRouteAssistantService
{
    private readonly string? _apiKey;

    public GeminiRouteAssistantService(IConfiguration configuration)
    {
        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                  ?? configuration["GEMINI_API_KEY"];
    }

    public async Task<RouteAssistantResult> GenerateRouteGuideAsync(RouteAssistantRequest request)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return new RouteAssistantResult
            {
                IsSuccess = false,
                ErrorMessage = "No se encontró la clave GEMINI_API_KEY en el servidor."
            };
        }

        var prompt = $@"
Eres un asistente de movilidad urbana segura para República Dominicana llamado RutaSegura RD.

Tu tarea es responder de forma útil, clara y práctica a una persona que necesita orientarse dentro de la ciudad.

Datos del usuario:
- Origen: {request.Origin}
- Destino: {request.Destination}
- Tipo de transporte preferido: {request.TransportType}
- Prioridad: {request.Priority}

Instrucciones de respuesta:
1. Responde en español claro.
2. Da una guía práctica de cómo podría dirigirse.
3. Si no conoces una ruta exacta real, dilo con honestidad y ofrece una orientación razonable.
4. Incluye recomendaciones de seguridad vial y seguridad personal.
5. Organiza la respuesta con estos títulos exactos:
Ruta sugerida
Transporte recomendado
Recomendaciones de seguridad
Observaciones
6. No uses Markdown.
7. No uses símbolos como ###, **, ---, *, o listas con formato especial.
8. Escribe todo limpio, natural y bonito para mostrarlo directamente en una página web.
9. No inventes números de rutas si no estás seguro.
10. Mantén un tono útil, profesional y local.
";

        try
        {
            var client = new Client(apiKey: _apiKey);
            Exception? lastException = null;

            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var response = await client.Models.GenerateContentAsync(
                        model: "gemini-2.5-flash",
                        contents: prompt
                    );

                    if (!string.IsNullOrWhiteSpace(response.Text))
                    {
                        return new RouteAssistantResult
                        {
                            IsSuccess = true,
                            UserQuestion = $"¿Cómo ir de {request.Origin} a {request.Destination}?",
                            ResponseText = CleanResponse(response.Text)
                        };
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt < 3)
                    {
                        await Task.Delay(attempt * 2000);
                    }
                }
            }

            return new RouteAssistantResult
            {
                IsSuccess = true,
                UserQuestion = $"¿Cómo ir de {request.Origin} a {request.Destination}?",
                ResponseText = CleanResponse(BuildFallbackGuide(request, lastException?.Message))
            };
        }
        catch (Exception ex)
        {
            return new RouteAssistantResult
            {
                IsSuccess = true,
                UserQuestion = $"¿Cómo ir de {request.Origin} a {request.Destination}?",
                ResponseText = CleanResponse(BuildFallbackGuide(request, ex.Message))
            };
        }
    }

    private static string CleanResponse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "No se recibió respuesta del modelo.";

        return text
            .Replace("###", "")
            .Replace("##", "")
            .Replace("**", "")
            .Replace("---", "")
            .Replace("* ", "• ")
            .Replace("*", "")
            .Trim();
    }

    private static string BuildFallbackGuide(RouteAssistantRequest request, string? technicalMessage)
    {
        return $@"
Ruta sugerida

Sal desde {request.Origin} con dirección hacia una vía principal que te conecte con el corredor más conveniente rumbo a {request.Destination}. Si usas transporte público, intenta abordar en una zona visible y con flujo de personas.

Transporte recomendado

Opción seleccionada: {request.TransportType}.
Prioridad seleccionada: {request.Priority}.
Si tu prioridad es seguridad, favorece rutas conocidas, zonas transitadas y evita transbordos innecesarios.

Recomendaciones de seguridad

Aborda en lugares iluminados y concurridos.
Evita mostrar objetos de valor.
Si viajas tarde, considera taxi o app.
Verifica siempre el entorno antes de desmontarte.

Observaciones

En este momento el asistente IA no pudo responder por alta demanda del servicio.
La aplicación te está mostrando una orientación base para que no te quedes sin respuesta.

Detalle técnico

{technicalMessage ?? "Sin detalle adicional."}
";
    }
}
