using EcoRAEE.Web.Data;
using EcoRAEE.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Controllers;

/// <summary>Módulo 3 - Material Educativo.</summary>
public class MaterialesController : Controller
{
    private readonly AppDbContext _db;
    public MaterialesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Materiales.OrderByDescending(m => m.FechaPublicacion).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Materiales.FirstOrDefaultAsync(m => m.Id == id);
        return item is null ? NotFound() : View(item);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaterialEducativo material)
    {
        if (!ModelState.IsValid) return View(material);
        _db.Add(material);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Material publicado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Materiales.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MaterialEducativo material)
    {
        if (id != material.Id) return NotFound();
        if (!ModelState.IsValid) return View(material);
        _db.Update(material);
        await _db.SaveChangesAsync();
        TempData["ok"] = "Material actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var item = await _db.Materiales.FirstOrDefaultAsync(m => m.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Materiales.FindAsync(id);
        if (item is not null)
        {
            _db.Materiales.Remove(item);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Material eliminado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
