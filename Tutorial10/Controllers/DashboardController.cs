using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorial10.Data;
using Tutorial10.Models;
using Tutorial10.ViewModels;

namespace Tutorial10.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IUserRepository _userRepository;

    public DashboardController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var notes = await _userRepository.GetNotesForUserAsync(userId);
        return View(new DashboardViewModel { Notes = notes });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote([Bind(Prefix = "Note")] AddNoteViewModel note)
    {
        var userId = GetCurrentUserId();

        if (!ModelState.IsValid)
        {
            var notes = await _userRepository.GetNotesForUserAsync(userId);
            return View("Index", new DashboardViewModel { Note = note, Notes = notes });
        }

        await _userRepository.AddNoteAsync(new UserNote
        {
            AppUserId = userId,
            Title = note.Title.Trim(),
            Content = note.Content.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        });

        return RedirectToAction(nameof(Index));
    }

    private Guid GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(value!);
    }
}
