using System.ComponentModel.DataAnnotations;

namespace Client.Models;

/// <summary>
/// Represents patient verification info view model
/// </summary>
public class PatientModelVM
{
    [Required(ErrorMessage = "Health Card Number is required")]
    [Display(Name = "Health Card Number")]
    public string HealthCardNumber { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of Birth is required")]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Captcha is required")]
    public string CaptchaInput { get; set; } = string.Empty;
}
