using System.Collections.ObjectModel;
using Lab2.Models;

namespace Lab2.Services;

public class ContactService
{
    private int _nextId = 1;

    public ObservableCollection<ContactItem> Contacts { get; } = new();

    public ContactService()
    {
        AddContact(new ContactItem
        {
            Name = "Олена Коваленко",
            Phone = "+380501112233",
            Email = "olena.k@example.com",
            Category = "Робота",
            IsFavorite = true
        });

        AddContact(new ContactItem
        {
            Name = "Максим Петренко",
            Phone = "+380672223344",
            Email = "m.petrenko@example.com",
            Category = "Навчання",
            IsFavorite = false
        });
    }

    public ContactItem? GetById(int id) =>
        Contacts.FirstOrDefault(c => c.Id == id);

    public void AddContact(ContactItem contact)
    {
        contact.Id = _nextId++;
        Contacts.Add(contact);
    }

    public void UpdateContact(ContactItem updated)
    {
        var existing = GetById(updated.Id);
        if (existing is null)
            return;

        int index = Contacts.IndexOf(existing);
        Contacts[index] = updated;
    }

    public void RemoveContact(ContactItem contact) =>
        Contacts.Remove(contact);
}