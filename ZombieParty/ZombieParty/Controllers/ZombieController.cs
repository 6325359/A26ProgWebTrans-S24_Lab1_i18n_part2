using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using ZombieParty.Models;
using ZombieParty.Models.Data;
using ZombieParty.Utility;
using ZombieParty.ViewModels;

namespace ZombieParty.Controllers
{
    public class ZombieController : Controller
    {
        private ZombiePartyDbContext _baseDonnees { get; set; }
        private readonly IWebHostEnvironment _webHostEnvironment;
        // S24 Labo 1 - PARTIE 5 : Localizer injecté pour traduire les titres et messages TempData
        private readonly IStringLocalizer<ZombieController> _localizer;

        public ZombieController(ZombiePartyDbContext baseDonnees, IWebHostEnvironment webHostEnvironment, IStringLocalizer<ZombieController> localizer)
        {
            _baseDonnees = baseDonnees;
            _webHostEnvironment = webHostEnvironment;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = _localizer["IndexTitle"].Value;
            List<Zombie> zombiesList = await _baseDonnees.Zombies.OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();

            return View(zombiesList);
        }

        public async Task<IActionResult> StrongestZombies()
        {
            ViewData["Title"] = _localizer["StrongestTitle"].Value;
            List<Zombie> zombiesList = await _baseDonnees.Zombies.Where(z => z.Point >= 8).OrderBy(z => z.Name).Include(z => z.ZombieType).ToListAsync();

            return View(zombiesList);
        }

        public async Task<IActionResult> Delete(int id)
        {
            ViewData["Title"] = _localizer["DeleteTitle"].Value;
            Zombie? zombie = await _baseDonnees.Zombies.Include(z => z.ZombieType).FirstOrDefaultAsync(z => z.Id == id);
            if (zombie == null)
            {
                return NotFound();
            }

            return View(zombie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            Zombie? zombie = await _baseDonnees.Zombies.FindAsync(id);
            if (zombie == null)
            {
                return NotFound();
            }

            _baseDonnees.Zombies.Remove(zombie);
            await _baseDonnees.SaveChangesAsync();
            // .Value requis pour sérialiser le message traduit dans TempData
            TempData[AppConstants.Success] = _localizer["TerminatedSuccess", zombie.Name].Value;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = _localizer["EditTitle"].Value;
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.Zombie = await _baseDonnees.Zombies.FindAsync(id);
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ZombieVM zombieVM)
        {
            // Si le modèle est valide, le zombie est modifié et nous sommes redirigés vers Index
            if (ModelState.IsValid)
            {
                string webRootPath = _webHostEnvironment.WebRootPath; // Chemin des images de zombies
                var files = HttpContext.Request.Form.Files; // Nouvelle image récupérée

                if (files.Count > 0)
                {
                    // Nom de fichier généré, unique
                    string fileName = Guid.NewGuid().ToString();
                    // Chemin pour les images du zombie
                    var uploads = Path.Combine(webRootPath, AppConstants.ImagePathZombies);
                    // Extraire l'extension du fichier
                    var extenstion = Path.GetExtension(files[0].FileName);

                    // Créer un canal pour transférer le fichier
                    using (var filesStreams = new FileStream(Path.Combine(uploads, fileName + extenstion), FileMode.Create))
                    {
                        files[0].CopyTo(filesStreams);
                    }

                    // Nom du fichier avec son extension enregistré en BD
                    zombieVM.Zombie.Image = fileName + extenstion;
                }

                _baseDonnees.Zombies.Update(zombieVM.Zombie);
                await _baseDonnees.SaveChangesAsync();
                TempData[AppConstants.Success] = _localizer["ModifiedSuccess", zombieVM.Zombie.Name].Value;
                return this.RedirectToAction("Index");
            }

            ViewData["Title"] = _localizer["EditTitle"].Value;
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = _localizer["CreateTitle"].Value;
            ZombieVM zombieVM = new ZombieVM();
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieVM zombieVM)
        {
            // Si le modèle est valide, le zombie est ajouté et nous sommes redirigés vers Index
            if (ModelState.IsValid)
            {
                string webRootPath = _webHostEnvironment.WebRootPath; // Chemin des images de zombies
                var files = HttpContext.Request.Form.Files; // Nouvelle image récupérée

                if (files.Count > 0)
                {
                    // Nom de fichier généré, unique
                    string fileName = Guid.NewGuid().ToString();
                    // Chemin pour les images du zombie
                    var uploads = Path.Combine(webRootPath, AppConstants.ImagePathZombies);
                    // Extraire l'extension du fichier
                    var extenstion = Path.GetExtension(files[0].FileName);

                    // Créer un canal pour transférer le fichier
                    using (var filesStreams = new FileStream(Path.Combine(uploads, fileName + extenstion), FileMode.Create))
                    {
                        files[0].CopyTo(filesStreams);
                    }

                    // Nom du fichier avec son extension enregistré en BD
                    zombieVM.Zombie.Image = fileName + extenstion;
                }

                await _baseDonnees.Zombies.AddAsync(zombieVM.Zombie);
                await _baseDonnees.SaveChangesAsync();
                TempData[AppConstants.Success] = _localizer["AddedSuccess", zombieVM.Zombie.Name].Value;
                return this.RedirectToAction("Index");
            }

            ViewData["Title"] = _localizer["CreateTitle"].Value;
            zombieVM.ZombieTypeSelectList = _baseDonnees.ZombieTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.Id.ToString()
            }).OrderBy(t => t.Text);

            return View(zombieVM);
        }
    }
}
