using Ywmina.Infrastructure.Enum;

public class Contact
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public ContactType Type { get; set; } // Enum
    public ContactStatus Status { get; set; } = ContactStatus.New; // Enum
    public string Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
