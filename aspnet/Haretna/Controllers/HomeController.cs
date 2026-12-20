using Haretna.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Haretna.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index(string? lang)
        {
            var model = new HomeViewModel { IsArabic = lang == "ar" };
            return View(model);
        }
    }
}
