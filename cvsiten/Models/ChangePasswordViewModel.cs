using cvsiten.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace cvsiten.Models
{
    public class ChangePasswordViewModel
    {

        [Required(ErrorMessage = "Ange ditt nuvarande lösenord.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Ange ett nytt lösenord.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Lösenordet måste vara minst {2} tecken långt.", MinimumLength = 6)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Bekräfta ditt nya lösenord.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Det nya lösenordet och bekräftelsen matchar inte.")]
        public string ConfirmNewPassword { get; set; }
    }
}
