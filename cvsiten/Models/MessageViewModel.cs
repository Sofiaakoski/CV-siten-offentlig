using System.ComponentModel.DataAnnotations;

namespace cvsiten.Models
{
    public class MessageViewModel
    {
        public Message Message { get; set; }
       
        public string FromAnonymousName { get; set; }
        [Required(ErrorMessage ="Du måste ange ditt namn")]
        [StringLength(50,ErrorMessage ="Namnet kan inte vara längre än 50 tecken")]
        public string SenderName { get; set; }
        [Required(ErrorMessage ="Du måste ange din epost")]
        [StringLength(60, ErrorMessage = "Max 40 tecken")]

        public string SenderEmail { get; set; }
        public DateTime SendDate { get; set; }
        public bool DeleteMessage { get; set; } = false;
        [Required(ErrorMessage ="Du måste ange mottagarens namn")]
        [StringLength(1000, ErrorMessage = "Max 1000 tecken")]

        public string ReceiverName { get; internal set; }
    }
}
