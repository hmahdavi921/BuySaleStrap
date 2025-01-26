using System.ComponentModel.DataAnnotations;

namespace BuySaleStrap.Models
{
    public class RegisterViewModel
    {


        [Required]
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; }

        [Required]
        [MaxLength(64)]
        [Display(Name = "نام و نام خانوادگی")]
        public string FullName { get; set; }



        //[Required]
        //[EmailAddress]
        //[Display(Name = "Email")]
        //public string Email { get; set; }

        //[Required]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        //public string Password { get; set; }

        //[DataType(DataType.Password)]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        //public string ConfirmPassword { get; set; }
    }
}
