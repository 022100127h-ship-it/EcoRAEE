using System.ComponentModel.DataAnnotations;

namespace EcoRAEE.Web.Models;

/// <summary>
/// Tipo de material educativo publicado.
/// </summary>
public enum TipoMaterial
{
    [Display(Name = "Infografía")]
    Infografia = 1,
    [Display(Name = "Video")]
    Video = 2,
    [Display(Name = "Documento PDF")]
    DocumentoPdf = 3,
    [Display(Name = "Noticia ambiental")]
    Noticia = 4
}

/// <summary>
/// Módulo 3 - Material Educativo.
/// Publica infografías, videos, documentos PDF y noticias ambientales.
/// </summary>
public class MaterialEducativo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de material")]
    public TipoMaterial Tipo { get; set; } = TipoMaterial.Infografia;

    [StringLength(600)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [StringLength(300)]
    [Url(ErrorMessage = "Ingrese una URL válida.")]
    [Display(Name = "Enlace / URL")]
    public string? Url { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de publicación")]
    public DateTime FechaPublicacion { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Indique el autor.")]
    [StringLength(120)]
    [Display(Name = "Autor / Responsable")]
    public string Autor { get; set; } = string.Empty;
}
