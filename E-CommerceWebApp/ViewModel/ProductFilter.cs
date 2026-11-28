namespace E_CommerceWebApp.ViewModel
{
    // Catalog filters
    public class ProductFilter
    {
        public string? SearchQuery { get; set; }
        public int? CategoryId { get; set; }
        public int? PrefectureId { get; set; }
        public int? DietId { get; set; }
        public string? SortBy { get; set; }

        public bool IsEmpty => string.IsNullOrEmpty(SearchQuery) && CategoryId == null && PrefectureId == null && DietId == null && string.IsNullOrEmpty(SortBy);
    }
}
