namespace E_CommerceWebApp.ViewModel
{
    public class HomeViewModel
    {
        public int TotalProducts { get; set; }
        public Product? Featured { get; set; }
        public IList<AisleViewModel> Aisles { get; set; } = new List<AisleViewModel>();
        // most common origins and diet labels, parsed from Product.Details
        public IList<TagCount> Prefectures { get; set; } = new List<TagCount>();
        public IList<TagCount> Diets { get; set; } = new List<TagCount>();
        // a product photo for each compartment that isn't an aisle (diet name / "prefecture" -> product id)
        public Dictionary<string, int> Covers { get; set; } = new();
    }

    public class AisleViewModel
    {
        public Category Category { get; set; }
        public int ProductCount { get; set; }
        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();
    }

    public record TagCount(string Name, int Count);
}
