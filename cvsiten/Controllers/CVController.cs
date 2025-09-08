using System;
using System.Security.Claims;
using cvsiten.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cvsiten.Controllers
{
    //Hanterar skapande, redigering och visning av CV:n
    public class CVController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public CVController(CVSitenContext context, UserManager<User> userManager)
            : base(context)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Add()

        {
            TempData.Remove("ErrorMessage");
            var username = User.Identity.Name;
            var currentUser = await _userManager.FindByNameAsync(username);

            // Kontrollera om användaren redan har ett CV
            var existingCv = await _context.CVs.FirstOrDefaultAsync(c => c.UserId == currentUser.Id);
            if (existingCv != null)
            {
                // Om användaren redan har ett CV, omdirigera till en annan sida
                return RedirectToAction("Edit", new { id = existingCv.Id });  
            }

            return View();
        }

        //Hanterar formilärdata och lägger till ett nytt CV
        [HttpPost]
        public async Task<IActionResult> Add(CVViewModel cvViewModel)
        {
            if (ModelState.IsValid)
            {
                var username = User.Identity.Name;
                var currentUser = await _userManager.FindByNameAsync(username);

                // Metod för Profilbild
                string profileImagePath = null;
                if (cvViewModel.ProfileImage != null)
                {
                    if (cvViewModel.ProfileImage.Length == 0) // Validerar om profilbild är tom
                    {
                        ModelState.AddModelError("ProfileImage", "Filen är tom. Vänligen välj en giltig fil.");
                        return View(cvViewModel);
                    }

                    var allowedMimeTypes = new List<string> { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };
                    if (!allowedMimeTypes.Contains(cvViewModel.ProfileImage.ContentType))
                    {
                        ModelState.AddModelError("ProfileImage", "Endast bildfiler är tillåtna. (JPEG, PNG, GIF, BMP, WEBP)");
                        return View(cvViewModel);
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");
                    Directory.CreateDirectory(uploadsFolder); // Skapa mappen om den inte finns
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(cvViewModel.ProfileImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await cvViewModel.ProfileImage.CopyToAsync(fileStream);
                    }

                    profileImagePath = $"/images/profiles/{uniqueFileName}";
                }

                CV cv = new CV
                {
                    UserId = currentUser.Id,
                    Description = cvViewModel.Description,
                    ProfileImagePath = profileImagePath
                };

                await _context.CVs.AddAsync(cv);
                await _context.SaveChangesAsync();

                foreach (var educationName in cvViewModel.Education)
                {
                    if (!string.IsNullOrEmpty(educationName))
                    {
                        var education = new Education
                        {
                            Name = educationName,
                            CVID = cv.Id
                        };
                        await _context.Educations.AddAsync(education);
                    }
                }

                foreach (var experienceName in cvViewModel.Experience)
                {
                    if (!string.IsNullOrEmpty(experienceName))
                    {
                        var experience = new Experience
                        {
                            Name = experienceName,
                            CVID = cv.Id
                        };
                        await _context.Experiences.AddAsync(experience);
                    }
                }

                foreach (var qualificationName in cvViewModel.Qualifications)
                {
                    if (!string.IsNullOrEmpty(qualificationName))
                    {
                        var qualification = new Qualification
                        {
                            Name = qualificationName,
                            CVID = cv.Id
                        };
                        await _context.Qualifications.AddAsync(qualification);
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("MyProfile", "Profile");
            }
            return View(cvViewModel);
        }

        //Visar vyn för att redigera ett CV
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var username = User.Identity?.Name;

            if (username == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var currentUser = await _userManager.FindByNameAsync(username);
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Användaren kunde inte hittas.";
                return RedirectToAction("Login", "Account");
            }

            var cv = await _context.CVs
                .Include(cv => cv.Educations)
                .Include(cv => cv.Experiences)
                .Include(cv => cv.Qualifications)
                .FirstOrDefaultAsync(u => u.Id == id); // Hämta CV:t baserat på ID

            if (cv == null)
            {
                TempData["ErrorMessage"] = "CV:t kunde inte hittas.";
                return RedirectToAction("MyProfile", "Profile");
            }

            if (cv.UserId != currentUser.Id)
            {
                TempData["ErrorMessage"] = "Du har inte behörighet att redigera detta CV.";
                return RedirectToAction("MyProfile", "Profile");
            }

            var model = new CVViewModel
            {
                Id = cv.Id,
                Description = cv.Description,
                Education = cv.Educations.Select(e => e.Name).ToList(),
                Experience = cv.Experiences.Select(e => e.Name).ToList(),
                Qualifications = cv.Qualifications.Select(q => q.Name).ToList(),
                ProfileImage = null
            };

            return View("Edit", model);
        }

        //Hanterar formulärdata för att uppdatera ett CV
        [HttpPost]
        public async Task<IActionResult> Edit(CVViewModel model, string action)
        {
            if (action == "AddEducation")
            {
                model.Education.Add("");
                return View("Edit", model);
            }

            if (action == "AddExperience")
            {
                model.Experience.Add("");
                return View("Edit", model);
            }

            if (action == "AddQualification")
            {
                model.Qualifications.Add("");
                return View("Edit", model);
            }

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            var cv = await _context.CVs
                .Include(c => c.Educations)
                .Include(c => c.Experiences)
                .Include(c => c.Qualifications)
                .FirstOrDefaultAsync(c => c.Id == model.Id);

            if (cv == null)
            {
                return NotFound();
            }

            cv.Description = model.Description;

            var existingEducations = _context.Educations.Where(e => e.CVID == cv.Id);
            _context.Educations.RemoveRange(existingEducations);
            foreach (var educationName in model.Education)
            {
                if (!string.IsNullOrEmpty(educationName))
                {
                    var newEducation = new Education
                    {
                        Name = educationName,
                        CVID = cv.Id
                    };
                    await _context.Educations.AddAsync(newEducation);
                }
            }

            var existingExperiences = _context.Experiences.Where(e => e.CVID == cv.Id);
            _context.Experiences.RemoveRange(existingExperiences);
            foreach (var experienceName in model.Experience)
            {
                if (!string.IsNullOrEmpty(experienceName))
                {
                    var newExperience = new Experience
                    {
                        Name = experienceName,
                        CVID = cv.Id
                    };
                    await _context.Experiences.AddAsync(newExperience);
                }
            }

            var existingQualifications = _context.Qualifications.Where(q => q.CVID == cv.Id);
            _context.Qualifications.RemoveRange(existingQualifications);
            foreach (var qualificationName in model.Qualifications)
            {
                if (!string.IsNullOrEmpty(qualificationName))
                {
                    var newQualification = new Qualification
                    {
                        Name = qualificationName,
                        CVID = cv.Id
                    };
                    await _context.Qualifications.AddAsync(newQualification);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("MyProfile", "Profile");
        }

    }
}
