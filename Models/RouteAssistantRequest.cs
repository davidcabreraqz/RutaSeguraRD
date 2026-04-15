using System.ComponentModel.DataAnnotations;

namespace RutaSeguraRD.Models;

public class RouteAssistantRequest
{
    [Required]
    [StringLength(100)]
    [Display(Name = "¿Dónde estás?")]
    public string Origin { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "¿A dónde vas?")]
    public string Destination { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de transporte")]
    public string TransportType { get; set; } = "Transporte público";

    [Required]
    [Display(Name = "Prioridad")]
    public string Priority { get; set; } = "Más seguro";
}
