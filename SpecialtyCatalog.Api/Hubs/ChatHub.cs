using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SpecialtyCatalog.Api.Data;
using SpecialtyCatalog.Api.Models;

namespace SpecialtyCatalog.Api.Hubs;

// Hub принимает запросы от браузера и отправляет события обратно.
public class ChatHub(AppDbContext db) : Hub
{
    private static string GroupName(int specialtyId) => $"specialty-{specialtyId}";

    // Подключаем посетителя к обсуждению и отправляем ему историю.
    public async Task JoinDiscussion(int specialtyId)
    {
        if (!await db.Specialties.AnyAsync(s => s.Id == specialtyId))
            throw new HubException("Специальность не найдена.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(specialtyId));
        var messages = await db.ChatMessages.AsNoTracking()
            .Where(m => m.SpecialtyId == specialtyId)
            .OrderByDescending(m => m.Id).Take(100).ToListAsync();
        messages.Reverse(); // старые сообщения.
        await Clients.Caller.SendAsync("ReceiveHistory", messages);
    }

    // Сохраняется сообщение и отправляется его посетителям этой специальности
    public async Task SendMessage(int specialtyId, string? author, string? text)
    {
        author = author?.Trim();
        text = text?.Trim();
        if (string.IsNullOrEmpty(author) || author.Length > 40 ||
            string.IsNullOrEmpty(text) || text.Length > 1000)
            throw new HubException("Укажите имя до 40 и сообщение до 1000 символов.");
        if (!await db.Specialties.AnyAsync(s => s.Id == specialtyId))
            throw new HubException("Специальность не найдена.");

        var message = new ChatMessage
        {
            SpecialtyId = specialtyId, Author = author, Text = text, SentAt = DateTime.UtcNow
        };
        db.ChatMessages.Add(message);
        await db.SaveChangesAsync();
        await Clients.Group(GroupName(specialtyId)).SendAsync("ReceiveMessage", message);
    }
}
