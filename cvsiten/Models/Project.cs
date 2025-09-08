using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cvsiten.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [StringLength(2500, ErrorMessage = "Max 2500 tecken")]
        public string Description { get; set; }
        public String Author { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey(nameof(Author))]
        public virtual User? User { get; set; }

        public virtual ICollection<UserProjects> UserProjects { get; set; }

    }
}
