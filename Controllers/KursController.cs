using Microsoft.AspNetCore.Mvc;
using KursSistem.Models;

namespace KursSistem.Controllers
{
    public class KursController:Controller
    {
        public IActionResult Index()
        { 
            var model = Repository.Uygulama;
            return View(model);
        }
        public IActionResult Basvuru()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Basvuru(Aday model)
        {
            if(Repository.Uygulama.Any(c => c.Email.Equals(model.Email)))
            {
                ModelState.AddModelError("","Daha önce başvurunuz alınmış durumda. Tekrar olmaz.");
            }

            if (ModelState.IsValid)
            {
                Repository.Ekle(model);
                return View("Feedback", model);
            }
            return View();
        }
    }
}