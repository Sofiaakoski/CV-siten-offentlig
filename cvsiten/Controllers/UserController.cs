using cvsiten.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;

namespace cvsiten.Controllers
{
    public class UserController : BaseController
    {
        public UserController(CVSitenContext context) : base(context)
        {
        }

        //Lägger till ny avändare
        [HttpPost]
        public IActionResult Add(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View(user);
            }
        }

        //Remove - Visar bekräftelsesidan för att ta bort en användare
        [HttpGet]
        public IActionResult Remove(string id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Användaren hittades inte.";
                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }

        //Tar bort en användare efter bekräftelse
        [HttpPost]
        public IActionResult RemoveConfirmed(string id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Användaren hittades inte.";
                return RedirectToAction("Index", "Home");
            }

            _context.Remove(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Användaren togs bort framgångsrikt.";
            return RedirectToAction("Index", "Home");
        }
    }
}
