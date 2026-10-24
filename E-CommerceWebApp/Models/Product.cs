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
        public string? Details { get; set; }
        public decimal Price { get; set; }
        // nav prop
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
