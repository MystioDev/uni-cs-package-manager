namespace uni_cs_package_manager.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<Package> SentPackages { get; set; } = new List<Package>();
    public ICollection<Package> ReceivedPackages { get; set; } = new List<Package>();
}
