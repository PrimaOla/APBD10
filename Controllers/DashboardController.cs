using System.Security.Claims;
using APBD10.Data;
using APBD10.Models;
using APBD10.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD10.Controllers;

[Authorize]
public sealed class DashboardController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var notes = await dbContext.UserNotes
            .Where(note => note.AppUserId == userId)
            .OrderByDescending(note => note.CreatedAt)
            .ToListAsync();

        ViewBag.NoteForm = new CreateNoteViewModel();

        return View(notes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(CreateNoteViewModel model)
    {
        var userId = GetCurrentUserId();

        if (!ModelState.IsValid)
        {
            var notes = await dbContext.UserNotes
                .Where(note => note.AppUserId == userId)
                .OrderByDescending(note => note.CreatedAt)
                .ToListAsync();

            ViewBag.NoteForm = model;

            return View("Index", notes);
        }

        var note = new UserNote
        {
            AppUserId = userId,
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.UserNotes.Add(note);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(rawUserId, out var userId))
        {
            throw new InvalidOperationException("Authenticated user id is missing.");
        }

        return userId;
    }
}
