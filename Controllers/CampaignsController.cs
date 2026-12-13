using HospitalFundraising.Data;
using HospitalFundraising.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Controllers;

public class CampaignsController : Controller
{
    private readonly AppDbContext _db;
    public CampaignsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string search)
    {
        var q = _db.Campaigns.Include(c => c.Donations).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => EF.Functions.ILike(c.Title, $"%{search}%") || EF.Functions.ILike(c.Status, $"%{search}%"));
        ViewBag.Search = search;
        return View(await q.OrderByDescending(c => c.StartDate).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var c = await _db.Campaigns.Include(x => x.Donations).ThenInclude(d => d.Donor)
            .FirstOrDefaultAsync(x => x.Id == id);
        return c == null ? NotFound() : View(c);
    }

    public IActionResult Create() =>
        View(new Campaign { StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(3) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Campaign model)
    {
        if (await _db.Campaigns.AnyAsync(c => c.Title.ToLower() == model.Title.ToLower()))
            ModelState.AddModelError(nameof(model.Title), "A campaign with this title already exists.");
        if (!ModelState.IsValid) return View(model);
        try
        {
            _db.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Campaign '{model.Title}' was created.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not save the campaign. Please try again.");
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var c = await _db.Campaigns.FindAsync(id);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Campaign model)
    {
        if (id != model.Id) return NotFound();
        if (await _db.Campaigns.AnyAsync(c => c.Title.ToLower() == model.Title.ToLower() && c.Id != id))
            ModelState.AddModelError(nameof(model.Title), "Another campaign already uses this title.");
        if (!ModelState.IsValid) return View(model);
        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Campaign '{model.Title}' was updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not update the campaign. It may have been deleted.");
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var c = await _db.Campaigns.Include(x => x.Donations).FirstOrDefaultAsync(x => x.Id == id);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var c = await _db.Campaigns.FindAsync(id);
        if (c == null) return NotFound();
        if (await _db.Donations.AnyAsync(d => d.CampaignId == id))
        {
            TempData["Error"] = "This campaign has donations and cannot be deleted. Mark it as Cancelled instead.";
            return RedirectToAction(nameof(Index));
        }
        _db.Campaigns.Remove(c);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Campaign '{c.Title}' was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
