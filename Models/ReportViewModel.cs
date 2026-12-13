namespace HospitalFundraising.Models;

public class ReportViewModel
{
    // filters
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int? CampaignId { get; set; }
    public string FilterError { get; set; }

    // key figures
    public decimal TotalRaised { get; set; }
    public decimal AverageDonation { get; set; }
    public decimal LargestDonation { get; set; }
    public int DonationCount { get; set; }
    public int DonorCount { get; set; }
    public decimal Target { get; set; }
    public int TargetPercent => Target <= 0 ? 0 : (int)Math.Min(100, Math.Round(TotalRaised / Target * 100));

    // chart data
    public List<string> MonthLabels { get; set; } = new();
    public List<decimal> MonthTotals { get; set; } = new();
    public List<string> MethodLabels { get; set; } = new();
    public List<decimal> MethodTotals { get; set; } = new();
    public List<string> TypeLabels { get; set; } = new();
    public List<decimal> TypeTotals { get; set; } = new();
    public List<string> BandLabels { get; set; } = new();
    public List<int> BandCounts { get; set; } = new();

    // tables
    public List<CampaignStat> CampaignStats { get; set; } = new();
    public List<DonorStat> TopDonors { get; set; } = new();
}

public class CampaignStat
{
    public string Title { get; set; }
    public string Status { get; set; }
    public decimal Target { get; set; }
    public decimal Raised { get; set; }
    public int Gifts { get; set; }
    public int Donors { get; set; }
    public decimal Average => Gifts == 0 ? 0 : Raised / Gifts;
    public int Percent => Target <= 0 ? 0 : (int)Math.Min(100, Math.Round(Raised / Target * 100));
}

public class DonorStat
{
    public string Name { get; set; }
    public string Type { get; set; }
    public int Gifts { get; set; }
    public decimal Total { get; set; }
    public double Share { get; set; }
}
