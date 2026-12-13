using System.ComponentModel.DataAnnotations;

namespace EcoRAEE.Web.Models;

/// <summary>
/// Módulo 1 - Campañas Ambientales.
/// Registra las campañas de sensibilización sobre el manejo de RAEE.
/// </summary>
public class Campania
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la campaña es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre de la campaña")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Indique el lugar de la campaña.")]
    [StringLength(150)]
    [Display(Name = "Lugar")]
    public string Lugar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique el responsable.")]
    [StringLength(120)]
    [Display(Name = "Responsable")]
    public string Responsable { get; set; } = string.Empty;

    [StringLength(600)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    // Relaciones
    public ICollection<Participante> Participantes { get; set; } = new List<Participante>();
    public ICollection<RecoleccionRAEE> Recolecciones { get; set; } = new List<RecoleccionRAEE>();
}
