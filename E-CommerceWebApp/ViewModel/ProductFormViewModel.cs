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

        [Required(ErrorMessage = "The {0} field is required.")]
        [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "The {0} must be between {1} and {2}.")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Range(0, 100000, ErrorMessage = "The {0} must be between {1} and {2}.")]
        [Display(Name = "Stock")]
        public int UnitsInStock { get; set; } = 25;

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Aisle")]
        public int? CategoryId { get; set; }

        [Display(Name = "Prefecture")]
        public int? PrefectureId { get; set; }

        [StringLength(100, ErrorMessage = "The {0} must be at most {1} characters long.")]
        [Display(Name = "Size")]
        public string? Size { get; set; }

        public List<int> DietIds { get; set; } = new();
        public List<int> AllergenIds { get; set; } = new();

        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }

        [Display(Name = "Gallery photos")]
        public List<IFormFile>? GalleryPhotos { get; set; }

        public bool HasPhoto { get; set; }
        public List<int> ExistingGalleryImageIds { get; set; } = new();
        public List<int> RemoveGalleryImageIds { get; set; } = new();

        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> Prefectures { get; set; } = new();
        public List<SelectListItem> Diets { get; set; } = new();
        public List<SelectListItem> Allergens { get; set; } = new();

        public static ProductFormViewModel From(Product product) => new()
        {
            ProductID = product.ProductID,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            UnitsInStock = product.UnitsInStock,
            CategoryId = product.CategoryId,
            PrefectureId = product.PrefectureId,
            Size = product.Size,
            DietIds = product.Diets.Select(d => d.DietID).ToList(),
            AllergenIds = product.Allergens.Select(a => a.AllergenID).ToList(),
            HasPhoto = product.ProductImageID != null,
        };

        // diets and allergens are the rows from the database; only the ones ticked on the form are kept
        public void ApplyTo(Product product, IEnumerable<Diet> diets, IEnumerable<Allergen> allergens)
        {
            product.ProductName = ProductName.Trim();
            product.Description = Description?.Trim() ?? "";
            product.Price = Price;
            product.UnitsInStock = Math.Max(0, UnitsInStock);
            product.CategoryId = CategoryId!.Value;
            product.PrefectureId = PrefectureId;
            product.Size = string.IsNullOrWhiteSpace(Size) ? null : Size.Trim();

            product.Diets.Clear();
            foreach (var diet in diets.Where(d => DietIds.Contains(d.DietID)))
                product.Diets.Add(diet);
            product.Allergens.Clear();
            foreach (var allergen in allergens.Where(a => AllergenIds.Contains(a.AllergenID)))
                product.Allergens.Add(allergen);
        }

        public static ProductImage ToImage(IFormFile photo, int sortOrder = 0)
        {
            using var memoryStream = new MemoryStream();
            photo.CopyTo(memoryStream);
            return new ProductImage { CreatedAt = DateTime.Now, ImageData = memoryStream.ToArray(), SortOrder = sortOrder };
        }
    }
}
