using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace cvsiten.Models
{
    public class ProjectViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vänligen ange ett projektnamn.")]
        [StringLength(50, ErrorMessage = "Max 50 tecken")]

        public string Name { get; set; }

        [Required(ErrorMessage = "Vänligen ange en projektbeskrivning.")]
        [StringLength(500, ErrorMessage = "Max 500 tecken")]

        public string Description { get; set; }

        public List<string> UserProjects { get; set; } = new List<string>();

        public List<SelectListItem>? Projects { get; set; }
        public int SelectedProjectId { get; set; }

        public string? Author { get; set; }
    }

}
