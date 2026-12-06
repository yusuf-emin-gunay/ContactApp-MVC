namespace ProjeAdi.Models;
public class Contact
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }  // ? null olabilir anlamına gelir
    public string? Title { get; set; }
    public string? Notes { get; set; }
}