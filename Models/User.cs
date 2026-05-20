namespace CarSharing.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string LicenseNo { get; set; } = "";
    public string PasswordHash { get; private set; } = "";
    public string Role { get; set; } = "customer";
    public List<Booking> Bookings { get; } = new();

    public User(int id, string name, string email, string phone, string licenseNo,
                string password = "changeme", string role = "customer")
    {
        Id = id; Name = name; Email = email;
        Phone = phone; LicenseNo = licenseNo; Role = role;
        PasswordHash = HashPassword(password);
    }

    public void Register() => Console.WriteLine($"  [User] {Name} registered (id={Id}).");

    public bool Login(string password) => PasswordHash == HashPassword(password);

    public void UpdateProfile(string name)
    {
        Name = name;
        Console.WriteLine($"  [User] Profile updated: {Name}.");
    }

    public List<Booking> GetBookings() => Bookings;

    private static string HashPassword(string password) =>
        Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(password)));

    public override string ToString() => $"User#{Id} {Name} <{Email}> [{Role}]";
}
