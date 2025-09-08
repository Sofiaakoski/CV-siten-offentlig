using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace cvsiten.Models
{
    public class CV
    {
        [Key]
        public int Id {  get; set; }
        public String UserId { get; set; }

        [Required]
        public string Description { get; set; }
        


        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        public virtual ICollection<Education> Educations { get; set; } = new List<Education>();

        public virtual ICollection<Experience> Experiences { get; set; } = new List<Experience>();

        public virtual ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();

        public string? ProfileImagePath { get; set; }

        public CV(String userId, String description) {
            UserId = userId;
            Description = description;
        }

        public CV() { }
    }

}
