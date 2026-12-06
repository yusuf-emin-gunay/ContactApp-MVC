using ProjeAdi.Models;

namespace ProjeAdi.Services;

public class InMemoryContactRepository : IContactRepository
{
    private readonly List<Contact> _contacts;
    private int _nextId = 1;

    public InMemoryContactRepository()
    {
        _contacts = new List<Contact>();

        // seed data
        var seed = new List<Contact>()
        {
            new() { FirstName = "Mehmet", LastName = "Kaya", Email = "mehmet@example.com", Phone = "0555 111 22 33", Company = "Kaya Yazılım", Title = "Proje Yöneticisi" },
            new() { FirstName = "Elif", LastName = "Çetin", Email = "elif@example.com", Phone = "0555 222 33 44", Company = "Tekno A.Ş.", Title = "Backend Geliştirici" },
            new() { FirstName = "Can", LastName = "Aydın", Email = "can@example.com", Phone = "0555 333 44 55", Company = "Bulut Sistemleri", Title = "DevOps Mühendisi" },
            new() { FirstName = "Zeynep", LastName = "Bulut", Email = "zeynep@example.com", Phone = "0555 444 55 66", Company = "Veri Analitik", Title = "Veri Bilimci" },
            new() { FirstName = "Emre", LastName = "Arslan", Email = "emre@example.com", Phone = "0555 555 66 77", Company = "Mobil Çözümler", Title = "iOS Geliştirici" },
            new() { FirstName = "Selin", LastName = "Koç", Email = "selin@example.com", Phone = "0555 666 77 88", Company = "Dijital Ajans", Title = "UI/UX Tasarımcı" }
        };

        foreach (var c in seed)
        {
            c.Id = _nextId++;
            _contacts.Add(c);
        }
    }

    public IEnumerable<Contact> GetAll() =>
        _contacts
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName);

    public Contact? GetById(int id) =>
        _contacts.FirstOrDefault(c => c.Id == id);

    public Contact Add(Contact contact)
    {
        contact.Id = _nextId++;
        _contacts.Add(contact);
        return contact;
    }

    public bool Update(Contact contact)
    {
        var existing = GetById(contact.Id);
        if (existing is null)
            return false;

        existing.FirstName = contact.FirstName;
        existing.LastName = contact.LastName;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        existing.Company = contact.Company;
        existing.Title = contact.Title;
        existing.Notes = contact.Notes;
        return true;
    }

    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null)
            return false;

        return _contacts.Remove(existing);
    }
}