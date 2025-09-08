using cvsiten.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace cvsiten.Controllers
{
    public class ProjectController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public ProjectController(CVSitenContext context, UserManager<User> userManager)
            : base(context)
        {
            _userManager = userManager;
        }

        //Visar en lista över alla projekt
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Hämtar alla projekt från databasen
            var projectList = await _context.Projects
                .Include(p => p.User)
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .ToListAsync();

            //Filtrerar bort privata användare från projektlistan för utloggade användare
            foreach (var projects in projectList)
            {
                if (projects.User.StatusPrivate && !User.Identity.IsAuthenticated)
                {
                    projects.User = null;
                }

                foreach (var userProjects in projects.UserProjects)
                {
                    if (userProjects.User.StatusPrivate && !User.Identity.IsAuthenticated)
                    {
                        userProjects.User = null;
                    }
                }
            }
            return View(projectList);
        }

        //Visar vyn för att lägga till ett nytt projekt
        [HttpGet]
        public IActionResult Add()
        {
            var model = new ProjectViewModel
            {
                Projects = _context.Projects
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Name
                    }).ToList()
            };
            return View(model);
        }

        //Hanterar formulärdata och lägger till ett nytt projekt
        [HttpPost]
        public async Task<IActionResult> Add(ProjectViewModel projectViewModel)
        {
            if (ModelState.IsValid)
            {
                if (projectViewModel.Id > 0) // Om projektet redan finns (ID > 0)
                {
                    var project = await _context.Projects.FindAsync(projectViewModel.Id);
                    if (project == null)
                    {
                        return NotFound();
                    }

                    project.Name = projectViewModel.Name; // Uppdatera projektets namn
                    project.Description = projectViewModel.Description;
                    _context.Projects.Update(project);
                }
                else // Om projektet inte finns (nytt projekt)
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

                    var project = new Project
                    {
                        Name = projectViewModel.Name,
                        Description = projectViewModel.Description,
                        Author = currentUser.Id,
                        CreatedDate = DateTime.UtcNow
                    };

                    await _context.Projects.AddAsync(project);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(projectViewModel);
        }

        //Visar vyn för att redigera ett projekt
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var username = User.Identity?.Name;

            if (username == null)
            {
                TempData["ErrorMessage"] = "Du måste vara inloggad för att redigera ett projekt.";
                return RedirectToAction("Login", "Account");
            }

            var currentUser = await _userManager.FindByNameAsync(username); 
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Användaren kunde inte hittas.";
                return RedirectToAction("Login", "Account");
            }

            var project = await _context.Projects
                .Include(p => p.UserProjects)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                TempData["ErrorMessage"] = "Projektet kunde inte hittas.";
                return RedirectToAction("Index", "Home");
            }

            if (project.Author != currentUser.Id) //Kontrollera om den inloggade användaren är författaren
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProjectViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                UserProjects = project.UserProjects.Select(up => up.UserID).ToList()
            };

            return View("Add", model);
        }

        //Hanterar formulärdata för att ansluta en användare till ett projekt
        [HttpPost]
        public async Task<IActionResult> JoinProject(ProjectViewModel model)
        {
            if (model == null || model.SelectedProjectId <= 0)
            {
               TempData["ErrorMessage"] = "Ogiltigt projektval. Vänligen försök igen.";
                return RedirectToAction("Index", "Home");
            }

            var username = User.Identity?.Name;
            if (username == null)
            {
                TempData["ErrorMessage"] = "Du måste vara inloggad för att ansluta till ett projekt.";
                return RedirectToAction("Login", "Account");
            }

            var currentUser = await _userManager.FindByNameAsync(username);
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Användaren kunde inte hittas.";
                return RedirectToAction("Login", "Account");
            }

            var selectedProject = await _context.Projects.FindAsync(model.SelectedProjectId);
            if (selectedProject == null)
            {
                TempData["ErrorMessage"] = "Det valda projektet finns inte.";
                return RedirectToAction("Index", "Home");
            }

            var existingUserProject = await _context.UserProjects
                .FirstOrDefaultAsync(up => up.ProjectID == model.SelectedProjectId && up.UserID == currentUser.Id);

            if (existingUserProject != null)
            {
                TempData["ErrorMessage"] = "Du är redan medlem i detta projekt.";
                return RedirectToAction("Index", "Home");
            }

            // Skapa en ny relation mellan användaren och projektet
            var userProject = new UserProjects
            {
                ProjectID = model.SelectedProjectId,
                UserID = currentUser.Id
            };

            await _context.UserProjects.AddAsync(userProject);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Du har framgångsrikt anslutit dig till projektet.";

            return RedirectToAction("Index", "Home");
        }
    }
}
