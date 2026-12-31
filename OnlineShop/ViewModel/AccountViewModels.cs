using System.ComponentModel.DataAnnotations;

namespace OnlineShop.ViewModel
{
    public class RegisterViewModel
    {
        // One word of letters (of any language) and digits, without spaces. Saved in User.FullName.
        [Required(ErrorMessage = "User name is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "User name must have 2 to 20 characters")]
        [RegularExpression(@"^[\p{L}0-9]+$", ErrorMessage = "User name can have letters and digits only, without spaces")]
        [Display(Name = "User name")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        // name@domain.ending: the ending after the last dot has at least 2 letters (.com, .net, .co.il ...)
        [RegularExpression(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$",
            ErrorMessage = "Email must look like name@example.com, with an ending such as .com or .co.il")]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Password must have at least 8 characters, with a capital letter, a small letter and a digit")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must have at least 8 characters, with a capital letter, a small letter and a digit")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Type the password again")]
        [Compare("Password", ErrorMessage = "The two passwords are not the same")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = "";
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "This is not a valid email address")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        // The page the user wanted before he or she was sent to the login page
        public string? ReturnUrl { get; set; }
    }
}
