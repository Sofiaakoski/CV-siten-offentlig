using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using cvsiten.Models;
using Microsoft.EntityFrameworkCore;

namespace cvsiten.Controllers
{
    public class AccountController : BaseController
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(UserManager<User> userMngr, SignInManager<User> signInMngr, CVSitenContext context)
            : base(context)
        {
            _userManager = userMngr;
            _signInManager = signInMngr;
        }

        //Metod för att visa registreringssidan
        [HttpGet]
        public IActionResult Register()
        {
            return View(); 
        }

        //Hanterar registreringsdata och skapar ny användare
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                User user = new User(registerViewModel.FirstName, registerViewModel.LastName, registerViewModel.Address,
                    registerViewModel.PostalCode, registerViewModel.City, registerViewModel.PhoneNumber, registerViewModel.Email)
                {
                    UserName = registerViewModel.AnvandarNamn
                };

                var result = await _userManager.CreateAsync(user, registerViewModel.Losenord);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: true);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(registerViewModel);
        }

        //Visar inloggningssidan
        [HttpGet]
        public IActionResult LogIn()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        //Hanterar inloggningsdata och loggar in användaren
        [HttpPost]
        public async Task<IActionResult> LogIn(LoginViewModel loginViewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    loginViewModel.AnvandarNamn,
                    loginViewModel.Losenord,
                    isPersistent: loginViewModel.RememberMe, // Kom ihåg användaren om RememberMe är markerad
                    lockoutOnFailure: false); // Lås inte kontot vid misslyckade inloggningsförsök
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Fel användarnamn/lösenord.");
                }
            }
            return View(loginViewModel);
        }

        //Metod för att logga ut användaren
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        //Metod för att uppdatera profilen
        [HttpGet]
        public IActionResult UpdateProfile()
        {
            var username = User.Identity.Name;
            var user = _context.Users.FirstOrDefault(u => u.UserName == username);
            if (user == null)
            {
                return NotFound();
            }
            return View(user); // Visa vyn för att uppdatera profilen med användarens data
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Förhindra CSRF-attacker (att lura en autentiserad användare att utföra oavsiktliga åtgärder)
        public async Task<IActionResult> UpdateProfile(User model)
        {
            if (ModelState.IsValid)
            {
                TempData.Remove("ErrorMessage");
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

                // Uppdatera användarens egenskaper med värden från formuläret
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Address = model.Address;
                user.PostalCode = model.PostalCode;
                user.City = model.City;
                user.PhoneNumber = model.PhoneNumber;
                user.Email = model.Email;
                user.StatusPrivate = model.StatusPrivate;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Dina uppgifter har uppdaterats.";
                    return RedirectToAction("UpdateProfile");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(model); // Om uppdateringen misslyckades, visa formuläret igen med felmeddelanden
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        //Metod för att ändra lösenord
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                TempData.Remove("ErrorMessage");
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Användaren kunde inte hittas. Logga in igen.";
                    return RedirectToAction("Login");
                }

                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                    TempData["SuccessMessage"] = "Lösenordet har ändrats.";
                    return View(model);
                }

                foreach (var error in result.Errors)
                {
                    if (error.Code == "PasswordMismatch")
                    {
                        ModelState.AddModelError("CurrentPassword", "Ditt nuvarande lösenord är inte korrekt.");
                    }
                    else

                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            TempData["ErrorMessage"] = "Det gick inte att ändra lösenordet";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string searchString)
        {
            if (_context == null)
            {
                return BadRequest("Databascontexten är inte tillgänglig.");
            }

            if (_context.Users == null)
            {
                return BadRequest("User-tabellen är inte tillgänglig i databasen.");
            }

            // Skapa en fråga för att hämta användare från databasen
            var users = _context.Users.AsQueryable()
                .Where(u => !u.StatusPrivate || User.Identity.IsAuthenticated);

            if (!string.IsNullOrEmpty(searchString))
            {
                users = users.Where(u => u.UserName.Contains(searchString));
            }

            var searchResults = await users.ToListAsync(); // Utför frågan och hämta resultaten

            if (!searchResults.Any())
            {
                return View("Users", new List<User>());
            }

            return View("Users", searchResults);
        }
    }
}
