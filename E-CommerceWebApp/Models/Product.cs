namespace E_CommerceWebApp.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public int? ProductImageID { get; set; }
        public ProductImage? ProductImage { get; set; }
        [Required]
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int UnitsInStock { get; set; } = 100;
        [MaxLength(100)]
        public string? Size { get; set; }
        // nav prop
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int? PrefectureId { get; set; }
        public Prefecture? Prefecture { get; set; }
        public ICollection<Diet> Diets { get; set; } = new List<Diet>();
        public ICollection<Allergen> Allergens { get; set; } = new List<Allergen>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
