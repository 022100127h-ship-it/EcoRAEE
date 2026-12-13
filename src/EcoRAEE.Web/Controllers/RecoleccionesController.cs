using EcoRAEE.Web.Data;
using EcoRAEE.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 4 - Recolección de RAEE.</summary>
public class RecoleccionesController : Controller
{
    private readonly AppDbContext _db;
    public RecoleccionesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Recolecciones.Include(r => r.Campania).OrderByDescending(r => r.Fecha).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Recolecciones.Include(r => r.Campania).FirstOrDefaultAsync(r => r.Id == id);
        return item is null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCampanias();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecoleccionRAEE recoleccion)
    {
        if (!ModelState.IsValid) { await CargarCampanias(recoleccion.CampaniaId); return View(recoleccion); }
        _db.Add(recoleccion);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Recolección registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Recolecciones.FindAsync(id);
        if (item is null) return NotFound();
        await CargarCampanias(item.CampaniaId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecoleccionRAEE recoleccion)
    {
        if (id != recoleccion.Id) return NotFound();
        if (!ModelState.IsValid) { await CargarCampanias(recoleccion.CampaniaId); return View(recoleccion); }
        _db.Update(recoleccion);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Recolección actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Recolecciones.Include(r => r.Campania).FirstOrDefaultAsync(r => r.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Recolecciones.FindAsync(id);
        if (item is not null)
        {
            _db.Recolecciones.Remove(item);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Recolección eliminada.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCampanias(int? seleccion = null)
        => ViewBag.Campanias = new SelectList(
            await _db.Campanias.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", seleccion);
}
