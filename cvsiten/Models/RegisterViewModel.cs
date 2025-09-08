using System.ComponentModel.DataAnnotations;

namespace cvsiten.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ange ett förnamn")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zÅÄÖåäö\s]+$", ErrorMessage = "Förnamnet kan endast innehålla bokstäver.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Ange ett efternamn")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zÅÄÖåäö\s]+$", ErrorMessage = "Efternamnet kan endast innehålla bokstäver.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Ange en adress")]
        [StringLength(100, ErrorMessage = "Max 100 tecken")]
        [RegularExpression(@"^[A-Za-zÅÄÖåäö0-9\s,.-]+$", ErrorMessage = "Ange en giltig adress.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Ange postnummer")]
        [StringLength(5, ErrorMessage = "Max 5 tecken")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Postnumret måste bestå av exakt 5 siffror.")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Ange stad")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^[A-Za-zåäöÅÄÖ\s]+$", ErrorMessage = "Staden kan endast innehålla bokstäver.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Ange ett korrekt telefonnummer")]
        [StringLength(15, ErrorMessage = "Max 15 tecken")]
        [RegularExpression(@"^\+?\d{1,3}[-\s]?\d{1,4}[-\s]?\d{1,4}[-\s]?\d{1,4}[-\s]?\d{1,4}$", ErrorMessage = "Telefonnumret måste bestå av 10-15 siffror och kan innehålla '+' i början samt bindestreck/mellanslag.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ange en korrekt email")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [EmailAddress(ErrorMessage = "Ange en giltig emailadress.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vänligen skriv ett användarnamn.")]
        [StringLength(30, ErrorMessage = "Användarnamnet får inte överstiga 30 tecken.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Användarnamnet kan endast innehålla bokstäver, siffror och understreck.")]
        public string AnvandarNamn { get; set; }

        [Required(ErrorMessage = "Vänligen skriv lösenord.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Lösenordet måste vara minst 8 tecken långt.")]
        [StringLength(40, ErrorMessage = "Max 40 tecken")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", ErrorMessage = "Lösenordet måste innehålla minst en stor bokstav, en siffra och ett specialtecken.")]
        public string Losenord { get; set; }

        [Required(ErrorMessage = "Vänligen bekräfta lösenordet")]
        [DataType(DataType.Password)]
        [Compare("Losenord", ErrorMessage = "Lösenorden matchar inte.")]
        public string BekraftaLosenord { get; set; }
    }
}
