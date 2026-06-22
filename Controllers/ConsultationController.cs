using FormsAndValidation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FormsAndValidation.Controllers
{
    public class ConsultationController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View(new UserModel());
        }

        [HttpPost]
        public IActionResult Register(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = "Ви успішно зареєструвалися на консультацію!";

            return RedirectToAction("Register");
        }
    }
}
