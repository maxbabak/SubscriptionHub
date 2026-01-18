namespace register.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }

    public DateTime BirthDate { get; set; }

    public string Email { get; set; } = null!;

    public List<Subscription> Subscriptions { get; set; } = new();
}