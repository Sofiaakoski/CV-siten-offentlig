using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using cvsiten.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cvsiten.Controllers
{
    //Hanterar Huvudsidan
    public class HomeController : BaseController
    {
        public HomeController(CVSitenContext _context) : base(_context)
        {
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Hämtar de senaste 5 CV:na som tillhör aktiva och offentliga användare eller inloggade användare
            var latestCVs = _context.CVs
                .Include(cv => cv.User)
                .Where(cv => cv.User.IsActive && 
                        (cv.User.StatusPrivate == false || User.Identity.IsAuthenticated))
                .OrderByDescending(cv => cv.Id)
                .Take(5)
                .ToList();

            // Hämtar de senaste 5 projekten
            var latestProjects = _context.Projects
                .Include(p => p.User)
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .Where(p => p.User.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .Take(5)
                .ToList();

            if (!User.Identity.IsAuthenticated) //Kontrollerar så att endast de användare som är offentliga syns som deltagare i utloggat läge
            {
                foreach (var project in latestProjects)
                {
                    if (project.User?.StatusPrivate == true)
                    {
                        project.User = null; // Döljer användaren
                    }

                    project.UserProjects = project.UserProjects
                        .Where(up => up.User?.IsActive == true && up.User?.StatusPrivate == false)
                        .ToList();
                }
            }

            else
            {
                foreach (var project in latestProjects)
                {
                    project.UserProjects = project.UserProjects
                        .Where(up => up.User?.IsActive == true) // Endast aktiva användare
                        .ToList();
                }
            }

            var viewModel = new HomePageViewModel
            {
                CVs = latestCVs,
                Projects = latestProjects
            };

            return View(viewModel);
        }
    }
}
