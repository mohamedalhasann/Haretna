using Haretna.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Haretna.Controllers
{
    [Authorize(Roles = "Admin")]   // only the Admin can use this page
    public class UserRolesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserRolesController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: list every Resident, and note who is also a Coordinator
        public async Task<IActionResult> Index()
        {
            var residents = await _userManager.GetUsersInRoleAsync("Resident");
            var coordinators = await _userManager.GetUsersInRoleAsync("Coordinator");
            ViewData["CoordinatorIds"] = coordinators.Select(u => u.Id).ToList();
            return View(residents);
        }

        // POST: add Coordinator (Resident stays)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Grant(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.AddToRoleAsync(user, "Coordinator");
                await _userManager.UpdateSecurityStampAsync(user);   // sign them out so new roles load
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: remove Coordinator (Resident stays)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Revoke(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.RemoveFromRoleAsync(user, "Coordinator");
                await _userManager.UpdateSecurityStampAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
