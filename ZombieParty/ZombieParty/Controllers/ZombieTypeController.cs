using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using ZombieParty.Models;
using ZombieParty.Models.Data;
using ZombieParty.Utility;
using ZombieParty.ViewModels;

namespace ZombieParty.Controllers
{
    public class ZombieTypeController : Controller
    {
        private ZombiePartyDbContext _baseDonnees { get; set; }
        // S24 Labo 1 - PARTIE 3 : Localizer injecté pour traduire les titres et messages TempData
        private readonly IStringLocalizer<ZombieTypeController> _localizer;

        public ZombieTypeController(ZombiePartyDbContext baseDonnees, IStringLocalizer<ZombieTypeController> localizer)
        {
            _baseDonnees = baseDonnees;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = _localizer["IndexTitle"].Value;
            List<ZombieType> zombieTypesList = await _baseDonnees.ZombieTypes.ToListAsync();

            return View(zombieTypesList);
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewData["Title"] = _localizer["DetailsTitle"].Value;
            var zombies = _baseDonnees.Zombies.Where(z => z.ZombieTypeId == id);

            ZombieTypeVM zombieTypeVM = new()
            {
                ZombieType = new(),
                ZombiesList = await zombies.ToListAsync(),
                ZombiesCount = await zombies.CountAsync(),
                PointsAverage = await zombies.AverageAsync(p => p.Point)
            };

            zombieTypeVM.ZombieType = await _baseDonnees.ZombieTypes.FirstOrDefaultAsync(zt => zt.Id == id);
            return View(zombieTypeVM);
        }

        // GET CREATE
        public IActionResult Create()
        {
            ViewData["Title"] = _localizer["CreateTitle"].Value;
            return View();
        }

        // POST CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieType zombieType)
        {
            if (ModelState.IsValid)
            {
                await _baseDonnees.ZombieTypes.AddAsync(zombieType);
                _baseDonnees.SaveChanges();
                // .Value est obligatoire pour stocker une chaîne simple dans TempData
                TempData[AppConstants.Success] = _localizer["AddedSuccess", zombieType.TypeName].Value;
                return this.RedirectToAction("Index");
            }

            ViewData["Title"] = _localizer["CreateTitle"].Value;
            return this.View(zombieType);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = _localizer["EditTitle"].Value;
            ZombieType? zombieType = await _baseDonnees.ZombieTypes.FindAsync(id);

            return View(zombieType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ZombieType zombieType)
        {
            if (ModelState.IsValid)
            {
                _baseDonnees.ZombieTypes.Update(zombieType);
                await _baseDonnees.SaveChangesAsync();
                TempData[AppConstants.Success] = _localizer["ModifiedSuccess", zombieType.TypeName].Value;
                return this.RedirectToAction("Index");
            }

            ViewData["Title"] = _localizer["EditTitle"].Value;
            return View(zombieType);
        }

        public async Task<IActionResult> Delete(int id)
        {
            ViewData["Title"] = _localizer["DeleteTitle"].Value;
            ZombieType? zombieType = await _baseDonnees.ZombieTypes.FindAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            return View(zombieType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            ZombieType? zombieType = await _baseDonnees.ZombieTypes.FindAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            _baseDonnees.ZombieTypes.Remove(zombieType);
            await _baseDonnees.SaveChangesAsync();
            TempData[AppConstants.Success] = _localizer["RemovedSuccess", zombieType.TypeName].Value;
            return RedirectToAction("Index");
        }
    }
}
