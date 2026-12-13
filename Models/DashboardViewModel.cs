namespace HospitalFundraising.Models;

public class DashboardViewModel
{
    public decimal TotalRaised { get; set; }
    public int DonationCount { get; set; }
    public int DonorCount { get; set; }
    public int ActiveCampaigns { get; set; }
    public List<CampaignProgress> Campaigns { get; set; } = new();
    public List<Donation> Recent { get; set; } = new();
}

public class CampaignProgress
{
    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Target { get; set; }
    public decimal Raised { get; set; }
    public int Percent => Target <= 0 ? 0 : (int)Math.Min(100, Math.Round(Raised / Target * 100));
}
