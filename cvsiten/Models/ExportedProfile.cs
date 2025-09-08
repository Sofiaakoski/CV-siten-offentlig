public class ExportedProfile
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
    public string City { get; set; }
    public string PhoneNumber { get; set; }
    public ExportedCV? CV { get; set; }
    public List<ExportedProject>? Projects { get; set; } 
}

public class ExportedCV
{
    public string? Description { get; set; }
    public List<string>? Educations { get; set; }
    public List<string>? Experiences { get; set; }
    public List<string>? Qualifications { get; set; }
}


public class ExportedProject
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public DateTime CreatedDate { get; set; }
}
