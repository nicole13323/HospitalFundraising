using HospitalFundraising.Data;
using HospitalFundraising.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalRaised = await _db.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0,
            DonationCount = await _db.Donations.CountAsync(),
            DonorCount = await _db.Donors.CountAsync(),
            ActiveCampaigns = await _db.Campaigns.CountAsync(c => c.Status == "Active"),
            Campaigns = await _db.Campaigns.Where(c => c.Status == "Active")
                .Select(c => new CampaignProgress
                {
                    Id = c.Id, Title = c.Title, Target = c.TargetAmount,
                    Raised = c.Donations.Sum(d => (decimal?)d.Amount) ?? 0
                }).ToListAsync(),
            Recent = await _db.Donations.Include(d => d.Donor).Include(d => d.Campaign)
                .OrderByDescending(d => d.DonationDate).ThenByDescending(d => d.Id).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
