using EcoRAEE.Web.Data;
using EcoRAEE.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 1 - Gestión de Campañas Ambientales.</summary>
public class CampaniasController : Controller
{
    private readonly AppDbContext _db;
    public CampaniasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Campanias.OrderByDescending(c => c.Fecha).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var campania = await _db.Campanias
            .Include(c => c.Participantes)
            .Include(c => c.Recolecciones)
            .FirstOrDefaultAsync(c => c.Id == id);
        return campania is null ? NotFound() : View(campania);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Campania campania)
    {
        if (!ModelState.IsValid) return View(campania);
        _db.Add(campania);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Campaña registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var campania = await _db.Campanias.FindAsync(id);
        return campania is null ? NotFound() : View(campania);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Campania campania)
    {
        if (id != campania.Id) return NotFound();
        if (!ModelState.IsValid) return View(campania);
        _db.Update(campania);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Campaña actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var campania = await _db.Campanias.FirstOrDefaultAsync(c => c.Id == id);
        return campania is null ? NotFound() : View(campania);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var campania = await _db.Campanias.FindAsync(id);
        if (campania is not null)
        {
            _db.Campanias.Remove(campania);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Campaña eliminada.";
        }
        return RedirectToAction(nameof(Index));
    }
}
