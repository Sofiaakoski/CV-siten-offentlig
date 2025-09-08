using cvsiten.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.VisualBasic;

namespace cvsiten.Controllers
{
    public class MessageController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public MessageController(CVSitenContext context, UserManager<User> userManager)
            : base(context)
        {
            _userManager = userManager;
        }

        //Hanterar formulärdata och skickar ett meddelande
        [HttpPost]
        public async Task<IActionResult> SendMessage(Message message)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Kontrollera att alla obligatoriska fält är ifyllda.";
                return RedirectToAction("PublicProfile", "Profile", new { id = message.ReceiverId });
            }

            var userId = UserId; 
            if (!string.IsNullOrEmpty(userId))
            {
                message.SenderId = userId; //Sätter avsändarens ID om användaren är inloggad
            }
            else if (string.IsNullOrEmpty(message.FromAnonymousName) || string.IsNullOrEmpty(message.Content))
            {
                ModelState.AddModelError(string.Empty, "Fyll i alla obligatoriska fält.");
                return RedirectToAction("PublicProfile", "Profile", new { id = message.ReceiverId });
            }

            message.SendDate = DateTime.UtcNow; //Sätter sändningsdatum till aktuell tid
            message.IsRead = false;

            try
            {
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Meddelandet har skickats!";
                return RedirectToAction("PublicProfile", "Profile", new { id = message.ReceiverId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ett fel inträffade: {ex.Message}";
                return RedirectToAction("PublicProfile", "Profile", new { id = message.ReceiverId });
            }
        }
        
        //Hämtar användar-ID baserat på användarnamn
        public async Task<string?> GetUserIdByUsernameAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            return user?.Id;
        }

        public async Task<string?> GetUsernameById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user?.UserName;
        }

        [HttpGet]
        public async Task<IActionResult> Inbox()
        {
            var userId = UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            //Hämtar alla meddelanden
            var allMessages = await _context.Messages
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            var model = allMessages.Select(message => new MessageViewModel
            {
                Message = message,
                FromAnonymousName = message.FromAnonymousName,
                SenderName = message.SenderId != null ? GetUsernameById(message.SenderId).Result : message.FromAnonymousName,
                SenderEmail = message.Sender?.Email,
                SendDate = message.SendDate
            }).ToList();

            return View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(int messageId)
        {
            var userId = UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            //Hämtar meddelandet som ska markeras som läst
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == messageId && m.ReceiverId == userId);

            if (message == null)
            {
                TempData["Error"] = "Meddelandet kunde inte hittas eller tillhör inte dig.";
                var allMessages = await _context.Messages
                    .Where (m => m.ReceiverId == userId)
                    .OrderByDescending (m => m.SendDate)
                    .ToListAsync();

                var model = allMessages.Select(msg => new MessageViewModel
                {
                    Message = msg,
                    FromAnonymousName = msg.FromAnonymousName,
                    SenderName = msg.SenderId != null ? GetUsernameById(msg.SenderId).Result : msg.FromAnonymousName,
                    SenderEmail = msg.Sender?.Email,
                    SendDate = msg.SendDate
                }).ToList();
                
                return View("Inbox", model);
            }

            message.IsRead = true;

            _context.Messages.Update(message);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Meddelandet markerades som läst.";

            // Hämta alla meddelanden igen efter uppdatering
            var updatedMessages = await _context.Messages
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            var updatedModel = updatedMessages.Select(msg => new MessageViewModel
            {
                Message = msg,
                FromAnonymousName = msg.FromAnonymousName,
                SenderName = msg.SenderId != null ? GetUsernameById(msg.SenderId).Result : msg.FromAnonymousName,
                SenderEmail = msg.Sender?.Email,
                SendDate = msg.SendDate
            }).ToList();
            
            return View("Inbox", updatedModel);
        }

        [HttpPost]
        [Authorize]
        public IActionResult ConfirmDelete(int messageId)
        {
            // Hämtar meddelandet som ska raderas
            var message = _context.Messages
                .FirstOrDefault(m => m.Id == messageId);

            if (message == null)
            {
                TempData["Error"] = "Meddelandet kunde inte hittas.";
                return RedirectToAction("Inbox");
            }

            return View(new MessageViewModel
            {
                Message = message,
                SenderName = message.SenderId != null ? _userManager.FindByIdAsync(message.SenderId).Result?.UserName : message.FromAnonymousName
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var userId = UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == messageId && m.ReceiverId == userId);

            if (message == null)
            {
                TempData["Error"] = "Meddelandet kunde inte hittas eller tillhör inte dig.";
                return RedirectToAction("Inbox");
            }

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Meddelandet har raderats.";
            return RedirectToAction("Inbox");
        }
    }
}
