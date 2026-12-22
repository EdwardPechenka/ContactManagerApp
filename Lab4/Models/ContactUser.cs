using System.Text.Json.Serialization;

namespace Lab4.Models;

public class ContactUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public CompanyInfo? Company { get; set; }
    public AddressInfo? Address { get; set; }

    [JsonIgnore]
    public string CompanyName => Company?.Name ?? string.Empty;

    [JsonIgnore]
    public string City => Address?.City ?? string.Empty;
}

public class CompanyInfo
{
    public string Name { get; set; } = string.Empty;
}

public class AddressInfo
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}