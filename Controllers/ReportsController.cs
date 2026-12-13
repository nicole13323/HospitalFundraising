using System.Text;
using HospitalFundraising.Data;
using HospitalFundraising.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Controllers;

public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    // Applies the filters; returns the matching donations (small data set, so grouping is done in memory).
    private async Task<List<Donation>> Filter(DateTime? from, DateTime? to, int? campaignId)
    {
        var q = _db.Donations.Include(d => d.Donor).Include(d => d.Campaign).AsQueryable();
        if (from.HasValue) q = q.Where(d => d.DonationDate >= from.Value.Date);
        if (to.HasValue) q = q.Where(d => d.DonationDate <= to.Value.Date);
        if (campaignId.HasValue && campaignId > 0) q = q.Where(d => d.CampaignId == campaignId);
        return await q.OrderBy(d => d.DonationDate).ToListAsync();
    }

    public async Task<IActionResult> Index(DateTime? from, DateTime? to, int? campaignId)
    {
        var vm = new ReportViewModel { From = from, To = to, CampaignId = campaignId };
        if (from.HasValue && to.HasValue && from > to)
        {
            vm.FilterError = "The 'From' date must not be after the 'To' date. Dates were ignored.";
            from = to = null; vm.From = vm.To = null;
        }

        var donations = await Filter(from, to, campaignId);
        var allCampaigns = await _db.Campaigns.OrderBy(c => c.Title).ToListAsync();
        ViewBag.Campaigns = new SelectList(allCampaigns, "Id", "Title", campaignId);
        var scope = campaignId > 0 ? allCampaigns.Where(c => c.Id == campaignId).ToList()
                                   : allCampaigns.Where(c => c.Status != "Cancelled").ToList();

        vm.DonationCount = donations.Count;
        vm.DonorCount = donations.Select(d => d.DonorId).Distinct().Count();
        vm.Target = scope.Sum(c => c.TargetAmount);
        if (donations.Any())
        {
            vm.TotalRaised = donations.Sum(d => d.Amount);
            vm.AverageDonation = donations.Average(d => d.Amount);
            vm.LargestDonation = donations.Max(d => d.Amount);
        }

        foreach (var g in donations.GroupBy(d => new { d.DonationDate.Year, d.DonationDate.Month }).OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month))
        {
            vm.MonthLabels.Add(new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"));
            vm.MonthTotals.Add(g.Sum(d => d.Amount));
        }
        foreach (var g in donations.GroupBy(d => d.PaymentMethod).OrderByDescending(g => g.Sum(d => d.Amount)))
        { vm.MethodLabels.Add(g.Key); vm.MethodTotals.Add(g.Sum(d => d.Amount)); }
        foreach (var g in donations.GroupBy(d => d.Donor.DonorType))
        { vm.TypeLabels.Add(g.Key); vm.TypeTotals.Add(g.Sum(d => d.Amount)); }

        var bands = new (string Label, Func<decimal, bool> Test)[]
        {
            ("Under 100K", a => a < 100_000), ("100K – 1M", a => a >= 100_000 && a < 1_000_000),
            ("1M – 10M", a => a >= 1_000_000 && a < 10_000_000), ("10M and over", a => a >= 10_000_000)
        };
        foreach (var b in bands) { vm.BandLabels.Add(b.Label); vm.BandCounts.Add(donations.Count(d => b.Test(d.Amount))); }

        vm.CampaignStats = scope.Select(c =>
        {
            var ds = donations.Where(d => d.CampaignId == c.Id).ToList();
            return new CampaignStat { Title = c.Title, Status = c.Status, Target = c.TargetAmount,
                Raised = ds.Sum(d => d.Amount), Gifts = ds.Count, Donors = ds.Select(d => d.DonorId).Distinct().Count() };
        }).OrderByDescending(c => c.Raised).ToList();

        vm.TopDonors = donations.GroupBy(d => d.Donor)
            .Select(g => new DonorStat { Name = g.Key.FullName, Type = g.Key.DonorType, Gifts = g.Count(), Total = g.Sum(d => d.Amount),
                Share = vm.TotalRaised == 0 ? 0 : (double)(g.Sum(d => d.Amount) / vm.TotalRaised * 100) })
            .OrderByDescending(x => x.Total).Take(5).ToList();

        return View(vm);
    }

    // Downloads the filtered donations as a CSV file (opens in Excel).
    public async Task<IActionResult> ExportCsv(DateTime? from, DateTime? to, int? campaignId)
    {
        if (from.HasValue && to.HasValue && from > to) from = to = null;
        var rows = await Filter(from, to, campaignId);
        string Q(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        var sb = new StringBuilder("Date,Reference,Campaign,Donor,DonorType,PaymentMethod,Amount (RWF)\r\n");
        foreach (var d in rows)
            sb.Append($"{d.DonationDate:yyyy-MM-dd},{Q(d.ReferenceNumber)},{Q(d.Campaign.Title)},{Q(d.Donor.FullName)},{d.Donor.DonorType},{d.PaymentMethod},{d.Amount:0.##}\r\n");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"fundraising_report_{DateTime.Today:yyyyMMdd}.csv");
    }
}
