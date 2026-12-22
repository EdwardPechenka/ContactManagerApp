namespace Lab2.Models;

public class ContactItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Category { get; set; } = "Робота";
    public bool IsFavorite { get; set; }
}