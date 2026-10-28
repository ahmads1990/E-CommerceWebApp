namespace E_CommerceWebApp.Services
{
    public static class PaginationHelper
    {
        public static (int sanitizedPageNumber, int lastPage) CalculatePaging(int requestedPageNumber, int totalRecords, int pageSize)
        {
            int safePageSize = pageSize <= 0 ? 20 : pageSize;
            int safeTotalRecords = Math.Max(0, totalRecords);
            int lastPage = Math.Max(1, (int)Math.Ceiling((double)safeTotalRecords / safePageSize));
            int sanitizedPageNumber = Math.Clamp(requestedPageNumber < 1 ? 1 : requestedPageNumber, 1, lastPage);
            return (sanitizedPageNumber, lastPage);
        }
    }
}
