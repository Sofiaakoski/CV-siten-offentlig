

using System.Security.Claims;
using System.Text;
using System.Xml.Serialization;
using cvsiten.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace cvsiten.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public ProfileController(CVSitenContext context, UserManager<User> userManager)
            : base(context)
        {
            _userManager = userManager;
        }

        //Visar vyn för att lägga till en profil
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        //Visar den inloggade användarens profil
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound("Användaren hittades inte.");
            }

            var user = await _context.Users
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Educations)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Experiences)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Qualifications)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            var model = new ProfileViewModel
            {
                User = user,
                CV = user.CV,
                ProfileViews = user.ProfileViews,
                IsActive = user.IsActive
            };
            return View(model);
        }

        //Hittar liknande profiler baserat på användarens CV
        private async Task<List<SimilarProfileViewModel>> FindSimilarProfilesAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentException("UserId är ogiltigt.");
            }

            var currentUserCv = await _context.CVs
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .Include(c => c.Qualifications)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (currentUserCv == null)
            {
                return new List<SimilarProfileViewModel>();
            }

            IQueryable<CV> allCvsQuery = _context.CVs
                .Include(c => c.User)
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .Include(c => c.Qualifications);

            if (!User.Identity.IsAuthenticated)
            {
                allCvsQuery = allCvsQuery.Where(c => c.User != null && !c.User.StatusPrivate);
            }

            var allCvs = await allCvsQuery.ToListAsync();

            // Hittar liknande profiler baserat på matchade attribut
            var similarProfiles = allCvs
                .Where(c => c.UserId != userId) // Exkluderar den aktuella användarens CV
                .Select(c =>
                {
                    var matchedAttributes = new List<string>();

                    matchedAttributes.AddRange(
                        c.Educations.Where(e => currentUserCv.Educations.Any(ce => ce.Name == e.Name))
                                    .Select(e => e.Name));
                    matchedAttributes.AddRange(
                        c.Experiences.Where(e => currentUserCv.Experiences.Any(ce => ce.Name == e.Name))
                                    .Select(e => e.Name));
                    matchedAttributes.AddRange(
                        c.Qualifications.Where(q => currentUserCv.Qualifications.Any(cq => cq.Name == q.Name))
                                        .Select(q => q.Name));

                    return new SimilarProfileViewModel
                    {
                        User = c.User,
                        MatchedAttributes = matchedAttributes
                    };
                })
                .Where(sp => sp.MatchedAttributes.Any()) // Filtrerar profiler med matchade attribut
                .ToList();

            return similarProfiles;
        }

        //Visar användarens inlagda personuppgifter
        [HttpGet]
        public IActionResult MyInfo(string name)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var requestedUser = _context.Users
                .Include(u => u.CV)
                .FirstOrDefault(u => u.UserName == name);

            if (requestedUser == null || requestedUser.Id != currentUserId)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(requestedUser);
        }

        //Uppdaterar info
        [HttpPost]
        [ValidateAntiForgeryToken] // Förhindra CSRF-attacker
        public async Task<IActionResult> MyInfo(User model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessages = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                TempData["Error"] = $"Valideringsfel: {errorMessages}";
                return View(model);
            }

            if (model.Id == null)
            {
                ModelState.AddModelError("", "Användar-ID saknas.");
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                ModelState.AddModelError("", "Användaren hittades inte.");
                return View(model);
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Address = model.Address;
            user.PostalCode = model.PostalCode;
            user.City = model.City;
            user.PhoneNumber = model.PhoneNumber;
            user.StatusPrivate = model.StatusPrivate;

            if (user.Email != model.Email)
            {
                var emailResult = await _userManager.SetEmailAsync(user, model.Email);
                if (!emailResult.Succeeded)
                {
                    foreach (var error in emailResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Dina uppgifter har uppdaterats.";
                return RedirectToAction("MyInfo", new { name = user.UserName });
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        //Lägger till ett nytt CV
        [HttpPost]
        public IActionResult Add(CVViewModel model)
        {


            if (ModelState.IsValid)
            {
                var cv = new CV
                {
                    Description = model.Description
                };

                _context.CVs.Add(cv); // Lägg till CV:t i databasen
                _context.SaveChanges();
                return RedirectToAction("CV", "MyCV");
            }
            else
            {
                return View(model);
            }
        }

        //Visar ett CV baserat på dess ID
        [HttpGet]
        public IActionResult MyCV(int id)
        {
            var cv = _context.CVs.Find(id);
            if (cv == null)
            {
                return NotFound();
            }
            return View(cv);
        }

        //Visar en användares offentliga profil
        [HttpGet]
        public async Task<IActionResult> PublicProfile(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound("Användar-ID är ogiltigt.");
            }

            var user = await _context.Users
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Educations)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Experiences)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Qualifications)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            bool isOwner = User.Identity.IsAuthenticated && User.FindFirstValue(ClaimTypes.NameIdentifier) == user.Id;

           
                if (!User.Identity.IsAuthenticated && user.StatusPrivate)
                {
                    return Unauthorized("Du måste vara inloggad för att se denna profil.");
                }
       

            if (!isOwner)
            {
                user.ProfileViews++;
                _context.SaveChanges();
            }

            var similarProfiles = await FindSimilarProfilesAsync(id);

            var viewModel = new ProfileViewModel
            {
                User = user,
                CV = user.CV,
                SimilarProfiles = similarProfiles
            };

            return View(viewModel);
        }

        //Visar alla projekt som den inloggade användaren deltar i
        [HttpGet]
        public async Task<IActionResult> MyProjects()
        {
            var username = User.Identity?.Name;
            if (username == null)
            {
                return Unauthorized();
            }

            var currentUser = await _userManager.FindByNameAsync(username);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var userId = currentUser.Id;

            // Hämta projekt som användaren deltar i
            var userProjects = await _context.UserProjects
                .Where(up => up.UserID == userId)
                .Include(up => up.Project)
                .ThenInclude(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .Select(up => new ProjectViewModel
                {
                    Id = up.Project.Id,
                    Name = up.Project.Name,
                    Description = up.Project.Description,
                    Author = up.Project.Author,
                    UserProjects = up.Project.UserProjects
                        .Select(up => $"{up.User.FirstName} {up.User.LastName}")
                        .ToList()
                })
                .ToListAsync();

            // Hämta projekt som användaren har skapat
            var createdProjects = await _context.Projects
                .Where(p => p.Author == userId)
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .Select(p => new ProjectViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Author = p.Author,
                    UserProjects = p.UserProjects
                        .Select(up => $"{up.User.FirstName} {up.User.LastName}")
                        .ToList()
                })
                .ToListAsync();

            // Kombinera och ta bort dubbletter av projekt
            var allProjects = userProjects
                .Concat(createdProjects)
                .GroupBy(p => p.Id) 
                .Select(g => g.First()) 
                .ToList();

            return View(allProjects);
        }

        //Visar en användares profil baserat på ID
        [HttpGet]
        public IActionResult Profile(string id)
        {
            // Hämta användaren och dess relaterade data från databasen
            var user = _context.Users
                .Include(u => u.CV)
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            var viewModel = new ProfileViewModel
            {
                User = user,
                ShowMessageModel = new MessageViewModel
                {
                    ReceiverName = user.Email
                }
            };

            return View(viewModel);
        }

        //Exporterar en användares profil till XML-format
        [HttpPost]
        public async Task<IActionResult> ExportProfileToXml(string userId)
        {
            var user = await _userManager.Users
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Educations)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Experiences)
                .Include(u => u.CV)
                .ThenInclude(cv => cv.Qualifications)
                .Include(u => u.UserProjects)
                .ThenInclude(up => up.Project)
                .ThenInclude(p => p.User) 
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            var profileData = new ExportedProfile
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Address = user.Address,
                PostalCode = user.PostalCode,
                City = user.City,
                PhoneNumber = user.PhoneNumber,
                CV = user.CV != null
                    ? new ExportedCV
                    {
                        Description = user.CV.Description,
                        Educations = user.CV.Educations?.Select(e => e.Name).ToList(),
                        Experiences = user.CV.Experiences?.Select(e => e.Name).ToList(),
                        Qualifications = user.CV.Qualifications?.Select(q => q.Name).ToList()
                    }
                    : null,
                Projects = user.UserProjects?.Select(up => new ExportedProject
                {
                    Name = up.Project.Name,
                    Description = up.Project.Description,
                    Author = up.Project.User != null ? $"{up.Project.User.FirstName} {up.Project.User.LastName}" : "Okänd författare", // Mostra Nome + Cognome
                    CreatedDate = up.Project.CreatedDate
                }).ToList()
            };

            var xmlSerializer = new XmlSerializer(typeof(ExportedProfile));
            var memoryStream = new MemoryStream();
            var writer = new StreamWriter(memoryStream, Encoding.UTF8);

            xmlSerializer.Serialize(writer, profileData);
            writer.Flush();
            memoryStream.Position = 0;

            var fileName = $"Profil_{user.FirstName}_{user.LastName}.xml";

            return File(memoryStream, "application/xml", fileName);
        }


        //Aktiverar användarens konto
        [HttpPost]
        public async Task<IActionResult> ActivateAccount()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            user.IsActive = true; //Sätter användarens konto till aktivt
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Kunde inte aktivera kontot.";
                return RedirectToAction("MyProfile");
            }

            TempData["SuccessMessage"] = "Ditt konto har aktiverats.";
            return RedirectToAction("MyProfile");
        }

        //Inaktiverar användarens konto
        [HttpPost]
        public async Task<IActionResult> DeactivateAccount()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Användaren hittades inte.");
            }

            user.IsActive = false; // Sätt användarens konto till inaktivt
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Kunde inte inaktivera kontot.";
                return RedirectToAction("MyProfile");
            }

            TempData["SuccessMessage"] = "Ditt konto har inaktiverats.";
            return RedirectToAction("MyProfile");
        }   
    }
}
