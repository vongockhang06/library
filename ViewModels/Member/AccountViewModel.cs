using System.ComponentModel.DataAnnotations;

namespace library.ViewModels.Member;

public static class AccountForms
{
    public const string Profile = "profile";
    public const string Password = "password";
}

public class UpdateProfileViewModel
{
    [Display(Name = "Full name")]
    [Required(ErrorMessage = "Enter your full name."), StringLength(30, ErrorMessage = "Use up to 30 characters.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your username."), StringLength(20, MinimumLength = 3, ErrorMessage = "Use 3 to 20 characters.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Enter your email."), EmailAddress(ErrorMessage = "Enter a valid email."), StringLength(100, ErrorMessage = "Use up to 100 characters.")]
    public string Email { get; set; } = "";

    [Display(Name = "Phone number")]
    [Required(ErrorMessage = "Enter your phone number."), RegularExpression(@"^\d{10}$", ErrorMessage = "Enter exactly 10 digits.")]
    public string PhoneNumber { get; set; } = "";
}

public class ChangePasswordViewModel
{
    [Display(Name = "Current password")]
    [Required(ErrorMessage = "Enter your current password."), DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = "";

    [Display(Name = "New password")]
    [Required(ErrorMessage = "Enter a new password."), MinLength(8, ErrorMessage = "Use at least 8 characters."), DataType(DataType.Password)]
    public string NewPassword { get; set; } = "";

    [Display(Name = "Confirm new password")]
    [Required(ErrorMessage = "Confirm the new password."), DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The two passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = "";
}

public class AccountViewModel
{
    public UpdateProfileViewModel Profile { get; set; } = new();
    public ChangePasswordViewModel Password { get; set; } = new();
}