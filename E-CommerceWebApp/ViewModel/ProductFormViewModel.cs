using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_CommerceWebApp.ViewModel
{
    // Create/edit form for a product; only these fields can be posted (no over-posting of the entity)
    public class ProductFormViewModel
    {
        public int? ProductID { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(200, ErrorMessage = "The {0} must be at most {1} characters long.")]
        [Display(Name = "Name")]
        public string ProductName { get; set; } = "";

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Specs")]
        public string? Details { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "The {0} must be between {1} and {2}.")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Aisle")]
        public int? CategoryId { get; set; }

        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }

        public bool HasPhoto { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();

        public static ProductFormViewModel From(Product product) => new()
        {
            ProductID = product.ProductID,
            ProductName = product.ProductName,
            Description = product.Description,
            Details = product.Details,
            Price = product.Price,
            CategoryId = product.CategoryId,
            HasPhoto = product.ProductImageID != null,
        };

        public void ApplyTo(Product product)
        {
            product.ProductName = ProductName.Trim();
            product.Description = Description?.Trim() ?? "";
            product.Details = string.IsNullOrWhiteSpace(Details) ? null : Details.Trim();
            product.Price = Price;
            product.CategoryId = CategoryId!.Value;
        }

        public static ProductImage ToImage(IFormFile photo)
        {
            using var memoryStream = new MemoryStream();
            photo.CopyTo(memoryStream);
            return new ProductImage { CreatedAt = DateTime.Now, ImageData = memoryStream.ToArray() };
        }
    }
}
