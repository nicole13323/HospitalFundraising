using System.ComponentModel.DataAnnotations;

namespace HospitalFundraising.Models;

public class Donation
{
    public static readonly string[] Methods = { "Mobile Money", "Bank Transfer", "Cash", "Card" };

    public int Id { get; set; }

    [Display(Name = "Campaign")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a campaign.")]
    public int CampaignId { get; set; }

    [Display(Name = "Donor")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a donor.")]
    public int DonorId { get; set; }

    [Display(Name = "Amount (RWF)")]
    [Range(100, 1000000000, ErrorMessage = "Amount must be between 100 and 1,000,000,000 RWF.")]
    public decimal Amount { get; set; }

    [Display(Name = "Donation Date")]
    [DataType(DataType.Date)]
    public DateTime DonationDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Select a payment method.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; }

    [Required(ErrorMessage = "Reference number is required.")]
    [StringLength(40, MinimumLength = 4, ErrorMessage = "Reference must be 4–40 characters.")]
    [Display(Name = "Reference No.")]
    public string ReferenceNumber { get; set; }

    [StringLength(300)]
    public string Notes { get; set; }

    public Campaign Campaign { get; set; }
    public Donor Donor { get; set; }
}
