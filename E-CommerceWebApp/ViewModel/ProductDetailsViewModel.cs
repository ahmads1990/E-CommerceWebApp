namespace E_CommerceWebApp.ViewModel
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public ProductDetails Details { get; set; }
        public IEnumerable<Product> SameOrigin { get; set; } = Enumerable.Empty<Product>();
        public IEnumerable<Product> SameCategory { get; set; } = Enumerable.Empty<Product>();
    }
}
