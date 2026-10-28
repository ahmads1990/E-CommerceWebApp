using E_CommerceWebApp.Services;

namespace E_CommerceWebApp.ViewModel
{
    public class PagedViewModel<T>
    {
        public T Data { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int LastPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public string? SearchQuery { get; set; }
        public ProductFilter Filter { get; set; } = new ProductFilter();

        public PagedViewModel(T data, int pageNumber, int pageSize, int totalRecords, string? searchQuery = null)
        {
            Data = data;
            PageSize = pageSize <= 0 ? 20 : pageSize;
            TotalRecords = Math.Max(0, totalRecords);

            var (safePage, lastPage) = PaginationHelper.CalculatePaging(pageNumber, TotalRecords, PageSize);
            PageNumber = safePage;
            LastPage = lastPage;
            TotalPages = lastPage;
            SearchQuery = searchQuery;
        }
    }
}
