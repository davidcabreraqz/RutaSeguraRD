namespace RutaSeguraRD.Models;

public class RouteAssistantResult
{
    public string UserQuestion { get; set; } = string.Empty;
    public string ResponseText { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}
