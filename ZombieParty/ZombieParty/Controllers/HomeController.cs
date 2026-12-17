using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;
using ZombieParty.Models;

namespace ZombieParty.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        // Localizer déjà injecté au laboratoire S23
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(ILogger<HomeController> logger, IStringLocalizer<HomeController> localizer)
        {
            _logger = logger;
            _localizer = localizer;
        }

        // S24 Labo 1 - PARTIE 2 : Passe le titre traduit de Home/Index via ViewData
        // (.Value retourne un string simple pour éviter tout souci de sérialisation)
        public IActionResult Index()
        {
            ViewData["Title"] = _localizer["HomeIndexTitle"].Value;
            return View();
        }

        // S24 Labo 1 - PARTIE 2 : Passe le titre traduit de Home/Privacy via ViewBag
        public IActionResult Privacy()
        {
            ViewBag.Title = _localizer["PrivacyTitle"].Value;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            var cookie = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture));
            var name = CookieRequestCultureProvider.DefaultCookieName;

            Response.Cookies.Append(name, cookie, new CookieOptions
            {
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddYears(1),
            });

            return LocalRedirect(returnUrl);
        }
    }
}
