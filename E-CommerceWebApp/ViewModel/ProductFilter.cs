namespace E_CommerceWebApp.ViewModel
{
    // Catalog filters; Tag matches text inside Product.Details (a prefecture or diet label)
    public class ProductFilter
    {
        public string? SearchQuery { get; set; }
        public int? CategoryId { get; set; }
        public string? Tag { get; set; }

        public bool IsEmpty => string.IsNullOrEmpty(SearchQuery) && CategoryId == null && string.IsNullOrEmpty(Tag);
    }
}
