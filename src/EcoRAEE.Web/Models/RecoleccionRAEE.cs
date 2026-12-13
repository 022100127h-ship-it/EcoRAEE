using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRAEE.Web.Models;

/// <summary>
/// Tipo de residuo de aparato eléctrico o electrónico (RAEE).
/// Clasificación referencial basada en categorías comunes de RAEE.
/// </summary>
public enum TipoResiduo
{
    [Display(Name = "Computadoras y laptops")]
    Computo = 1,
    [Display(Name = "Celulares y tablets")]
    Moviles = 2,
    [Display(Name = "Monitores y pantallas")]
    Pantallas = 3,
    [Display(Name = "Periféricos (teclados, mouse)")]
    Perifericos = 4,
    [Display(Name = "Cables y cargadores")]
    Cables = 5,
    [Display(Name = "Baterías y pilas")]
    Baterias = 6,
    [Display(Name = "Electrodomésticos")]
    Electrodomesticos = 7,
    [Display(Name = "Otros RAEE")]
    Otros = 8
}

/// <summary>
/// Módulo 4 - Recolección RAEE.
/// Registra el tipo de residuo, cantidad recolectada, lugar y fecha.
/// </summary>
public class RecoleccionRAEE
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Tipo de residuo")]
    public TipoResiduo Tipo { get; set; } = TipoResiduo.Computo;

    [Required(ErrorMessage = "Indique la cantidad recolectada.")]
    [Range(0.01, 100000, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    [Display(Name = "Cantidad recolectada (kg)")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal CantidadKg { get; set; }

    [Required(ErrorMessage = "Indique el lugar de recolección.")]
    [StringLength(150)]
    [Display(Name = "Lugar de recolección")]
    public string Lugar { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Campaña")]
    public int CampaniaId { get; set; }

    [ForeignKey(nameof(CampaniaId))]
    public Campania? Campania { get; set; }
}
