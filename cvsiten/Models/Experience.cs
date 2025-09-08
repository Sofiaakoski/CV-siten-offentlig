using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cvsiten.Models
{
    public class Experience
    {
        [Key]
        public int Id { get; set; }
        
        public string Name { get; set; }

        public int CVID { get; set; }

        [ForeignKey(nameof(CVID))]
        public virtual CV? CV { get; set; }

        public Experience(string name, int cvid)
        {
            Name = name;
            CVID = cvid; 
        }

        public Experience() { }

    }
}
