using cvsiten.Models;

public class SimilarProfileViewModel
{
    public User User { get; set; }
    public List<string> MatchedAttributes { get; set; } = new List<string>();
}
