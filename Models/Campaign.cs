using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalFundraising.Models;

public class Campaign : IValidatableObject
{
    public static readonly string[] Statuses = { "Active", "Completed", "Cancelled" };

    public int Id { get; set; }

    [Required(ErrorMessage = "Campaign title is required.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 120 characters.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Please describe the campaign.")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    public string Description { get; set; }

    [Display(Name = "Target Amount (RWF)")]
    [Range(10000, 10000000000, ErrorMessage = "Target must be between 10,000 and 10,000,000,000 RWF.")]
    public decimal TargetAmount { get; set; }

    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; } = "Active";

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [NotMapped]
    public decimal Raised => Donations?.Sum(d => d.Amount) ?? 0;

    [NotMapped]
    public int Percent => TargetAmount <= 0 ? 0 : (int)Math.Min(100, Math.Round(Raised / TargetAmount * 100));

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("End date must be after the start date.", new[] { nameof(EndDate) });
    }
}
