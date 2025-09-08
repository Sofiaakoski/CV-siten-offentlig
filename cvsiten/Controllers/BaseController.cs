using cvsiten.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Security.Claims;

namespace cvsiten.Controllers
{
    //Fungerar som en basklass för andra controllers i projektet.
    //Klassen innehåller gemensam funktionalitet som används av flera controllers.
    public class BaseController : Controller
    {
        //Ger åtkomst till databasen
        protected readonly CVSitenContext _context;

        //Konstruktor
        public BaseController(CVSitenContext context)
        {
            _context = context;
        }

        //Hämtar den aktuella användarens ID
        protected string? UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //Körs före varje action-metod i controllers som ärver från BaseController
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!string.IsNullOrEmpty(UserId))
            {
                var unreadMessageCount = _context.Messages
                    .Count(m => m.ReceiverId == UserId && !m.IsRead);
                ViewData["UnreadMessageCount"] = unreadMessageCount;
            }
            else
            {
                ViewData["UnreadMessageCount"] = 0;
            }

            base.OnActionExecuting(context);
        }
    }
}
