namespace cvsiten.Models
{
    public class ProfileViewModel
    {
        public User User { get; set; }
        public CV CV { get; set; }
   
        public string FirstName => User?.FirstName;
        public string LastName => User?.LastName;
        public string Email => User?.Email;
        public string Address => User?.Address;
        public string PostalCode => User?.PostalCode;
        public string City => User?.City;
        public string PhoneNumber => User?.PhoneNumber;
        public int ProfileViews { get; set; }

        public bool IsActive { get; set; }

        public MessageViewModel ShowMessageModel { get; set; }

        public List<SimilarProfileViewModel> SimilarProfiles { get; set; } = new List<SimilarProfileViewModel>();

       
    }
}
