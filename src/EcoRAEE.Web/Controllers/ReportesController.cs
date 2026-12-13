using EcoRAEE.Web.Data;
using EcoRAEE.Web.Helpers;
using EcoRAEE.Web.Models;
using EcoRAEE.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 5 - Reportes e indicadores de impacto social para la RSU.</summary>
public class ReportesController : Controller
{
    private readonly AppDbContext _db;
    public ReportesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var participantes = await _db.Participantes.Include(p => p.Campania).ToListAsync();
        var recolecciones = await _db.Recolecciones.Include(r => r.Campania).ToListAsync();

        var vm = new ReporteViewModel
        {
            TotalCampanias = await _db.Campanias.CountAsync(),
            TotalParticipantes = participantes.Count,
            TotalEstudiantes = participantes.Count(p => p.Tipo == TipoParticipante.Estudiante),
            TotalDocentes = participantes.Count(p => p.Tipo == TipoParticipante.Docente),
            TotalCiudadanos = participantes.Count(p => p.Tipo == TipoParticipante.Ciudadano),
            TotalMateriales = await _db.Materiales.CountAsync(),
            TotalKgRecolectados = recolecciones.Sum(r => r.CantidadKg),

            ParticipantesPorCampania = participantes
                .GroupBy(p => p.Campania!.Nombre)
                .Select(g => new ParticipantesPorCampania { Campania = g.Key, Cantidad = g.Count() })
                .OrderByDescending(x => x.Cantidad).ToList(),

            RaeePorCampania = recolecciones
                .GroupBy(r => r.Campania!.Nombre)
                .Select(g => new RaeePorCampania { Campania = g.Key, Kg = g.Sum(r => r.CantidadKg) })
                .OrderByDescending(x => x.Kg).ToList(),

            RaeePorTipo = recolecciones
                .GroupBy(r => r.Tipo)
                .Select(g => new RaeePorTipo { Tipo = g.Key.DisplayName(), Kg = g.Sum(r => r.CantidadKg) })
                .OrderByDescending(x => x.Kg).ToList()
        };

        return View(vm);
    }
}
