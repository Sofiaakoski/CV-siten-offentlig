using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cvsiten.Models
{
    public class Qualification
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public int CVID { get; set; }

        [ForeignKey(nameof(CVID))]
        public virtual CV? CV { get; set; }


        public Qualification(string name, int cvid)
        {
            Name = name;
            CVID = cvid;
        }

        public Qualification() { }
    }

}
