using System.ComponentModel.DataAnnotations;
using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.ViewModel
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Street address")]
        public string StreetAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Prefecture / Region")]
        public string? Prefecture { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Postal code")]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "The {0} field is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Delivery notes")]
        public string? OrderNotes { get; set; }

        public Cart? Cart { get; set; }
        public decimal Subtotal => Cart?.CartItems?.Sum(i => (i.Product?.Price ?? 0) * i.Amount) ?? 0;
        public int TotalItems => Cart?.CartItems?.Sum(i => i.Amount) ?? 0;
    }
}
