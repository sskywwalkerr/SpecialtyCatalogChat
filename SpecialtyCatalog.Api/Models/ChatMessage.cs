namespace SpecialtyCatalog.Api.Models;

public class ChatMessage
{
    public int Id { get; set; }
    public int SpecialtyId { get; set; }
    public string Author { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; }
}
