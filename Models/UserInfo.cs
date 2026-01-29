using System.ComponentModel.DataAnnotations;

namespace NCC.Models
{
    public class UserInfo
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required.")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile Number must be 10 digits.")]
        public string MobileNumber { get; set; } = string.Empty;
    }
}