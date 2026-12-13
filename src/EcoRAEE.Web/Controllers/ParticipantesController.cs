using EcoRAEE.Web.Data;
using EcoRAEE.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 2 - Gestión de Participantes.</summary>
public class ParticipantesController : Controller
{
    private readonly AppDbContext _db;
    public ParticipantesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Participantes.Include(p => p.Campania).OrderBy(p => p.NombreCompleto).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Participantes.Include(p => p.Campania).FirstOrDefaultAsync(p => p.Id == id);
        return item is null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCampanias();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Participante participante)
    {
        if (!ModelState.IsValid) { await CargarCampanias(participante.CampaniaId); return View(participante); }
        _db.Add(participante);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Participante registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Participantes.FindAsync(id);
        if (item is null) return NotFound();
        await CargarCampanias(item.CampaniaId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Participante participante)
    {
        if (id != participante.Id) return NotFound();
        if (!ModelState.IsValid) { await CargarCampanias(participante.CampaniaId); return View(participante); }
        _db.Update(participante);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Participante actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Participantes.Include(p => p.Campania).FirstOrDefaultAsync(p => p.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Participantes.FindAsync(id);
        if (item is not null)
        {
            _db.Participantes.Remove(item);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Participante eliminado.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCampanias(int? seleccion = null)
        => ViewBag.Campanias = new SelectList(
            await _db.Campanias.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", seleccion);
}
