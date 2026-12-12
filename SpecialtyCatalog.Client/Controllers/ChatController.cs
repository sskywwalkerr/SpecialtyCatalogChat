using Microsoft.AspNetCore.Mvc;
using SpecialtyCatalog.Client.Services;

namespace SpecialtyCatalog.Client.Controllers;

public class ChatController(SpecialtyApiClient api, IConfiguration configuration) : Controller
{
    // Загружается специальность, чтобы показать её название над обсуждением
    public async Task<IActionResult> Index(int id)
    {
        var specialty = await api.GetByIdAsync(id);
        if (specialty == null) return NotFound();
        ViewData["ApiBaseUrl"] = configuration["ApiBaseUrl"];
        return View(specialty);
    }
}
