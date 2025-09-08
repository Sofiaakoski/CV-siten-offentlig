using cvsiten.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cvsiten.Controllers
{
    public class SearchController : Controller
    {
        private readonly CVSitenContext _context;
        public SearchController(CVSitenContext context)
        {
            _context = context;
        }

        //Hanterar sökförfrågningar och visar sökresultat
        [HttpGet]
        [Route("Search")]
        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View("SearchResult", new List<ProfileViewModel>()); //Visa tom lista med felmeddelande
            }

            //Dela upp söksträngen i enskilda sökord
            var searchTerms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            //Kontrollera om användaren är inloggad
            var isUserLoggedIn = User.Identity.IsAuthenticated;

            //Sök efter användare baserat på inloggningsstatus, sökord och aktiva konton
            var results = _context.Users
                .Include(user => user.CV)
                    .ThenInclude(cv => cv.Educations)
                .Include(user => user.CV)
                    .ThenInclude(cv => cv.Experiences)
                .Include(user => user.CV)
                    .ThenInclude(cv => cv.Qualifications)
                .AsEnumerable() // Hämta data till minnet
                .Where(user =>
                user.IsActive &&
                (isUserLoggedIn || !user.StatusPrivate) &&
                    searchTerms.All(term =>
                        (user.FirstName != null && user.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                        (user.LastName != null && user.LastName.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                        (user.UserName != null && user.UserName.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                        (user.CV != null && user.CV.Educations != null && user.CV.Educations.Any(edu => edu.Name.Contains(term, StringComparison.OrdinalIgnoreCase))) ||
                        (user.CV != null && user.CV.Experiences != null && user.CV.Experiences.Any(exp => exp.Name.Contains(term, StringComparison.OrdinalIgnoreCase))) ||
                        (user.CV != null && user.CV.Qualifications != null && user.CV.Qualifications.Any(qual => qual.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    )
                )
                .Select(user => new ProfileViewModel
                {
                    User = user,
                    CV = user.CV,
                })
                .ToList(); 

            return View("SearchResult", results);
        }
    }
}
