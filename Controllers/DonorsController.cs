using HospitalFundraising.Data;
using HospitalFundraising.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Controllers;

public class DonorsController : Controller
{
    private readonly AppDbContext _db;
    public DonorsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string search)
    {
        var q = _db.Donors.Include(d => d.Donations).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(d => EF.Functions.ILike(d.FullName, $"%{search}%") || EF.Functions.ILike(d.Email, $"%{search}%"));
        ViewBag.Search = search;
        return View(await q.OrderBy(d => d.FullName).ToListAsync());
    }

    public IActionResult Create() => View(new Donor());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Donor model)
    {
        if (await _db.Donors.AnyAsync(d => d.Email.ToLower() == model.Email.ToLower()))
            ModelState.AddModelError(nameof(model.Email), "A donor with this email is already registered.");
        if (!ModelState.IsValid) return View(model);
        try
        {
            _db.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Donor '{model.FullName}' was added.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not save the donor. Please try again.");
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var d = await _db.Donors.FindAsync(id);
        return d == null ? NotFound() : View(d);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Donor model)
    {
        if (id != model.Id) return NotFound();
        if (await _db.Donors.AnyAsync(d => d.Email.ToLower() == model.Email.ToLower() && d.Id != id))
            ModelState.AddModelError(nameof(model.Email), "Another donor already uses this email.");
        if (!ModelState.IsValid) return View(model);
        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Donor '{model.FullName}' was updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not update the donor. It may have been deleted.");
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var d = await _db.Donors.Include(x => x.Donations).FirstOrDefaultAsync(x => x.Id == id);
        return d == null ? NotFound() : View(d);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var d = await _db.Donors.FindAsync(id);
        if (d == null) return NotFound();
        if (await _db.Donations.AnyAsync(x => x.DonorId == id))
        {
            TempData["Error"] = "This donor has recorded donations and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }
        _db.Donors.Remove(d);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Donor '{d.FullName}' was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
