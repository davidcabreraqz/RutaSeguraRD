using System.Text.Json;
using System.Text.Json.Serialization;

namespace RutaSeguraRD.Services;

public class RecaptchaVerificationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public RecaptchaVerificationService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<(bool IsSuccess, string? ErrorMessage)> VerifyAsync(string? token, string? remoteIp = null)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return (false, "Debes completar el captcha.");
        }

        var secret =
            Environment.GetEnvironmentVariable("RECAPTCHA_SECRET_KEY")
            ?? _configuration["RECAPTCHA_SECRET_KEY"];

        if (string.IsNullOrWhiteSpace(secret))
        {
            return (false, "No se encontró la configuración de reCAPTCHA en el servidor.");
        }

        var values = new Dictionary<string, string>
        {
            { "secret", secret },
            { "response", token }
        };

        if (!string.IsNullOrWhiteSpace(remoteIp))
        {
            values["remoteip"] = remoteIp;
        }

        var client = _httpClientFactory.CreateClient();

        using var content = new FormUrlEncodedContent(values);
        using var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);

        if (!response.IsSuccessStatusCode)
        {
            return (false, "No se pudo verificar el captcha en este momento.");
        }

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<RecaptchaVerifyResponse>(json);

        if (data is null)
        {
            return (false, "No se recibió una respuesta válida de reCAPTCHA.");
        }

        if (!data.Success)
        {
            var errors = data.ErrorCodes is { Length: > 0 }
                ? string.Join(", ", data.ErrorCodes)
                : "Captcha inválido.";

            return (false, $"Captcha no válido: {errors}");
        }

        return (true, null);
    }

    private sealed class RecaptchaVerifyResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("challenge_ts")]
        public string? ChallengeTs { get; set; }

        [JsonPropertyName("hostname")]
        public string? Hostname { get; set; }

        [JsonPropertyName("error-codes")]
        public string[]? ErrorCodes { get; set; }
    }
}
