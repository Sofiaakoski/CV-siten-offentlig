using System.ComponentModel.DataAnnotations;

namespace cvsiten.Models
{
    public class CVViewModel
    {
        [Required(ErrorMessage = "Vänligen ange en beskrivning.")]
        [StringLength(500, ErrorMessage = "Fältet får innehålla max 500 tecken")]
        public string Description { get; set; }
       
        public List<string> Education { get; set; } = new List<string>();
        
        public List<string> Experience { get; set; } = new List<string>();
        
        public List<string> Qualifications { get; set; } = new List<string>();

        public IFormFile? ProfileImage { get; set; } 
        public int Id { get;  set; }
    }
}

