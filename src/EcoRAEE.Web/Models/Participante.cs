using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRAEE.Web.Models;

/// <summary>
/// Tipo de participante en una campaña RAEE.
/// </summary>
public enum TipoParticipante
{
    [Display(Name = "Estudiante")]
    Estudiante = 1,
    [Display(Name = "Docente responsable")]
    Docente = 2,
    [Display(Name = "Ciudadano beneficiario")]
    Ciudadano = 3
}

/// <summary>
/// Módulo 2 - Participantes.
/// Estudiantes participantes, docentes responsables y ciudadanos beneficiarios.
/// </summary>
public class Participante
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(120)]
    [Display(Name = "Nombres y apellidos")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de participante")]
    public TipoParticipante Tipo { get; set; } = TipoParticipante.Estudiante;

    [StringLength(20)]
    [Display(Name = "Documento / Código")]
    public string? Documento { get; set; }

    [StringLength(120)]
    [EmailAddress(ErrorMessage = "Correo no válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [StringLength(20)]
    [Phone]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Required]
    [Display(Name = "Campaña")]
    public int CampaniaId { get; set; }

    [ForeignKey(nameof(CampaniaId))]
    public Campania? Campania { get; set; }
}
