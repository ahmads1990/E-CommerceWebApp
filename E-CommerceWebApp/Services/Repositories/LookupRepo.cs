using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services.Repositories
{
    public class LookupRepo : ILookupRepo
    {
        ApplicationDBContext _dbContext;
        public LookupRepo(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Prefecture>> GetPrefecturesAsync()
        {
            return await _dbContext.Prefectures.OrderBy(p => p.PrefectureID).ToListAsync();
        }
        public async Task<Prefecture?> GetPrefectureAsync(int prefectureID)
        {
            return await _dbContext.Prefectures.FirstOrDefaultAsync(p => p.PrefectureID == prefectureID);
        }
        public async Task<IEnumerable<Prefecture>> GetTopPrefecturesAsync(int take)
        {
            return await _dbContext.Prefectures
                        .Where(p => p.Products.Any())
                        .OrderByDescending(p => p.Products.Count())
                        .ThenBy(p => p.Name)
                        .Take(take)
                        .ToListAsync();
        }
        public async Task<IEnumerable<Diet>> GetDietsAsync()
        {
            return await _dbContext.Diets.OrderBy(d => d.DietID).ToListAsync();
        }
        public async Task<Diet?> GetDietAsync(int dietID)
        {
            return await _dbContext.Diets.FirstOrDefaultAsync(d => d.DietID == dietID);
        }
        public async Task<IEnumerable<Diet>> GetDietsInUseAsync()
        {
            return await _dbContext.Diets
                        .Where(d => d.Products.Any())
                        .OrderBy(d => d.DietID)
                        .ToListAsync();
        }
        public async Task<IEnumerable<Allergen>> GetAllergensAsync()
        {
            return await _dbContext.Allergens.OrderBy(a => a.AllergenID).ToListAsync();
        }
    }
}
