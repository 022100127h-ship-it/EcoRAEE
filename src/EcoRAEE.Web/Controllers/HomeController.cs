using System.Diagnostics;
using EcoRAEE.Web.Data;
using EcoRAEE.Web.Models;
using EcoRAEE.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new ReporteViewModel
        {
            TotalCampanias = await _db.Campanias.CountAsync(),
            TotalParticipantes = await _db.Participantes.CountAsync(),
            TotalMateriales = await _db.Materiales.CountAsync(),
            TotalKgRecolectados = await _db.Recolecciones.SumAsync(r => (decimal?)r.CantidadKg) ?? 0m
        };
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
