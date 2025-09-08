using cvsiten.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace cvsiten.Models
{
    [Serializable]
    public class Message
    {
        [Key]
        public int Id { get; set; }
        public string? Content { get; set; }
        public DateTime SendDate { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
        public string? SenderId { get; set; } // Id för inloggade användare
        public string? ReceiverId { get; set; }

        [RegularExpression(@"^[\p{L}\s]*$", ErrorMessage = "Vänligen ange endast bokstäver.")]
        [StringLength(1000, ErrorMessage = "Max 1000 tecken")]

        public string? FromAnonymousName { get; set; }

        [ForeignKey(nameof(SenderId))]
        [XmlIgnore]
        public virtual User? Sender { get; set; }

        [ForeignKey(nameof(ReceiverId))]
        [XmlIgnore]
        public virtual User? Receiver { get; set; }





    }
}