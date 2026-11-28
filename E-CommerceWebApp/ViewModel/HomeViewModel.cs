namespace E_CommerceWebApp.ViewModel
{
    public class HomeViewModel
    {
        public int TotalProducts { get; set; }
        public Product? Featured { get; set; }
        public IList<AisleViewModel> Aisles { get; set; } = new List<AisleViewModel>();
        // prefectures with the most products, and the diets that products have
        public IList<Prefecture> Prefectures { get; set; } = new List<Prefecture>();
        public IList<Diet> Diets { get; set; } = new List<Diet>();
        // a product photo for each compartment that isn't an aisle
        public Dictionary<int, int> DietCovers { get; set; } = new();
        public int? PrefectureCover { get; set; }
    }

    public class AisleViewModel
    {
        public Category Category { get; set; }
        public int ProductCount { get; set; }
        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();
    }
}
