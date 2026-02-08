using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MaturitaTagHelpers.Models;

namespace MaturitaTagHelpers.Controllers
{
    public class RegistrationController : Controller
    {
        // GET: Registration
        public IActionResult Index()
        {
            // TODO: Připravte data pro dropdown seznam oborů studia
            // Např. ViewBag.StudyFields = new List<SelectListItem> { ... };

            return View();
        }

        // POST: Registration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(StudentRegistration model)
        {
            // TODO: Zkontrolujte, zda je model platný pomocí ModelState.IsValid
            if (/* TODO: ModelState.IsValid */ false)
            {
                // TODO: Pokud je model platný, přesměrujte na Success view a předáte data
                // return View("Success", model);

                // Poznámka: zde by normálně byla logika pro uložení do databáze
            }

            // TODO: Pokud validace selže, znovu připravte data pro dropdown
            // ViewBag.StudyFields = new List<SelectListItem> { ... };

            // TODO: Vraťte zpět view s modelem, aby se zobrazily chyby
            return View(model);
        }
    }
}
