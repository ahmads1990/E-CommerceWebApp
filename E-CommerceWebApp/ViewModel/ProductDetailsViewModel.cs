namespace E_CommerceWebApp.ViewModel
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public List<int> GalleryImageIds { get; set; } = new();
        public IEnumerable<Product> SameOrigin { get; set; } = Enumerable.Empty<Product>();
        public IEnumerable<Product> SameCategory { get; set; } = Enumerable.Empty<Product>();
    }
}
