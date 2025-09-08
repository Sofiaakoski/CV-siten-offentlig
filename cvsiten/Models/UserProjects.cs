using System.ComponentModel.DataAnnotations.Schema;

namespace cvsiten.Models
{
    public class UserProjects
    {
        public String UserID { get; set; }
        [ForeignKey(nameof(UserID))]
        public virtual User User { get; set; }
        public int ProjectID { get; set; }

        [ForeignKey(nameof(ProjectID))]
        public virtual Project Project { get; set; }
    }
}
