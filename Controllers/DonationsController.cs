using HospitalFundraising.Data;
using HospitalFundraising.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Controllers;

public class DonationsController : Controller
{
    private readonly AppDbContext _db;
    public DonationsController(AppDbContext db) => _db = db;

    private async Task LoadLists(int? campaignId = null, int? donorId = null)
    {
        ViewBag.Campaigns = new SelectList(await _db.Campaigns.OrderBy(c => c.Title).ToListAsync(), "Id", "Title", campaignId);
        ViewBag.Donors = new SelectList(await _db.Donors.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", donorId);
    }

    public async Task<IActionResult> Index(string search)
    {
        var q = _db.Donations.Include(d => d.Campaign).Include(d => d.Donor).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(d => EF.Functions.ILike(d.ReferenceNumber, $"%{search}%") || EF.Functions.ILike(d.Donor.FullName, $"%{search}%")
                          || EF.Functions.ILike(d.Campaign.Title, $"%{search}%"));
        ViewBag.Search = search;
        return View(await q.OrderByDescending(d => d.DonationDate).ThenByDescending(d => d.Id).ToListAsync());
    }

    public async Task<IActionResult> Create(int? campaignId)
    {
        await LoadLists(campaignId);
        return View(new Donation { CampaignId = campaignId ?? 0 });
    }

    private async Task ValidateRules(Donation m, int? ignoreId = null)
    {
        if (m.DonationDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(m.DonationDate), "Donation date cannot be in the future.");
        if (await _db.Donations.AnyAsync(d => d.ReferenceNumber.ToLower() == m.ReferenceNumber.ToLower() && d.Id != ignoreId))
            ModelState.AddModelError(nameof(m.ReferenceNumber), "This reference number has already been recorded.");
        var campaign = await _db.Campaigns.FindAsync(m.CampaignId);
        if (campaign != null && campaign.Status != "Active")
            ModelState.AddModelError(nameof(m.CampaignId), $"This campaign is {campaign.Status} and cannot receive donations.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Donation model)
    {
        ModelState.Remove(nameof(Donation.Campaign));
        ModelState.Remove(nameof(Donation.Donor));
        await ValidateRules(model);
        if (!ModelState.IsValid) { await LoadLists(model.CampaignId, model.DonorId); return View(model); }
        try
        {
            _db.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Donation {model.ReferenceNumber} was recorded.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not save the donation. Check the selected campaign and donor.");
            await LoadLists(model.CampaignId, model.DonorId);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var d = await _db.Donations.FindAsync(id);
        if (d == null) return NotFound();
        await LoadLists(d.CampaignId, d.DonorId);
        return View(d);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Donation model)
    {
        if (id != model.Id) return NotFound();
        ModelState.Remove(nameof(Donation.Campaign));
        ModelState.Remove(nameof(Donation.Donor));
        await ValidateRules(model, id);
        if (!ModelState.IsValid) { await LoadLists(model.CampaignId, model.DonorId); return View(model); }
        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Donation {model.ReferenceNumber} was updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not update the donation. It may have been deleted.");
            await LoadLists(model.CampaignId, model.DonorId);
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var d = await _db.Donations.Include(x => x.Campaign).Include(x => x.Donor).FirstOrDefaultAsync(x => x.Id == id);
        return d == null ? NotFound() : View(d);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var d = await _db.Donations.FindAsync(id);
        if (d == null) return NotFound();
        _db.Donations.Remove(d);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Donation {d.ReferenceNumber} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
