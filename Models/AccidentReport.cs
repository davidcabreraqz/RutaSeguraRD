using System.ComponentModel.DataAnnotations;

namespace RutaSeguraRD.Models;

public class AccidentReport
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Ubicación del accidente")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Sector")]
    public string Sector { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Ciudad")]
    public string City { get; set; } = "Santo Domingo";

    [Required]
    [Display(Name = "Fecha y hora del accidente")]
    public DateTime AccidentDateTime { get; set; } = DateTime.Now;

    [Required]
    [StringLength(500)]
    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Nivel de gravedad")]
    public string Severity { get; set; } = string.Empty;

    [Range(-90, 90)]
    [Display(Name = "Latitud")]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    [Display(Name = "Longitud")]
    public double? Longitude { get; set; }

    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Fecha del reporte")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
