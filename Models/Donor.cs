using System.ComponentModel.DataAnnotations;

namespace HospitalFundraising.Models;

public class Donor
{
    public static readonly string[] Types = { "Individual", "Organization" };

    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(150)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\+?[0-9]{9,15}$", ErrorMessage = "Phone must contain 9–15 digits (optional leading +).")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Select a donor type.")]
    [Display(Name = "Donor Type")]
    public string DonorType { get; set; } = "Individual";

    [StringLength(200)]
    public string Address { get; set; }

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
