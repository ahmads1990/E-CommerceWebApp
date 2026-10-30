using E_CommerceWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebApp.Controllers
{
    [Authorize(Policy = CustomPolicies.canAccessAdmin)]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            var model = await _adminService.GetDashboardAsync();
            return View(model);
        }
    }
}

