using E_CommerceWebApp.ViewModel;

namespace E_CommerceWebApp.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardViewModel> GetDashboardAsync();
    }
}

