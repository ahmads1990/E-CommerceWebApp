namespace E_CommerceWebApp.Services.Repositories.Interfaces
{
    // Read-only access to the lookup tables (prefectures, diets, allergens)
    public interface ILookupRepo
    {
        Task<IEnumerable<Prefecture>> GetPrefecturesAsync();
        Task<Prefecture?> GetPrefectureAsync(int prefectureID);
        // prefectures that have products, most products first
        Task<IEnumerable<Prefecture>> GetTopPrefecturesAsync(int take);
        Task<IEnumerable<Diet>> GetDietsAsync();
        Task<Diet?> GetDietAsync(int dietID);
        // diets that at least one product has
        Task<IEnumerable<Diet>> GetDietsInUseAsync();
        Task<IEnumerable<Allergen>> GetAllergensAsync();
    }
}
