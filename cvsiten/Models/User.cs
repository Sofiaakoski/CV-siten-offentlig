using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace cvsiten.Models
{
    public class User : IdentityUser
    {
        [Key]
        [Required(ErrorMessage = "Ange ett förnamn")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zåäöÅÄÖ\s]+$", ErrorMessage = "Namnet kan endast innehålla bokstäver.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Ange ett efternamn")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zåäöÅÄÖ\s]+$", ErrorMessage = "Namnet kan endast innehålla bokstäver.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Ange en adress")]
        [StringLength(100, ErrorMessage = "Max 100 tecken")]
        [RegularExpression("^[A-Za-zÅÄÖåäö0-9\\s]+$", ErrorMessage = "Ange korrekt adress.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Ange postnummer")]
        [StringLength(5, ErrorMessage = "Max 5 tecken")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Postnumret måste bestå av exakt 5 siffror.")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Ange stad")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zåäöÅÄÖ\s]+$", ErrorMessage = "Namnet på stad kan endast innehålla bokstäver.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Ange ett korrekt telefonnummer")]
        [StringLength(15, ErrorMessage = "Max 15 tecken")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Telefonnumret måste bestå av 10-15 siffror och kan börja med '+'.")]
        public new string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ange en korrekt email")]                    
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"\A(?:[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)\Z", ErrorMessage = "Ange en giltig emailadress.")]
        public string Email { get; set; }
        public bool StatusPrivate { get; set; }

        public int ProfileViews { get; set; }

        public bool IsActive { get; set; }


        public virtual CV? CV {get; set; }
     
        public virtual ICollection<UserProjects>? UserProjects { get; set; }
        
        public User(string firstName, string lastName, string address, string postalCode, string city, string phoneNumber, string email)
        {
            FirstName = firstName;
            LastName = lastName;  
            Address = address;
            PostalCode = postalCode;
            City = city;
            PhoneNumber = phoneNumber;
            Email = email;
            ProfileViews = 0;
            IsActive = true;
        }

        public User() { }

    }
}
