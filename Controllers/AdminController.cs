using APBD10.Data;
using APBD10.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD10.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public sealed class AdminController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await dbContext.AppUsers
            .OrderBy(user => user.Email)
            .ToListAsync();

        return View(users);
    }
}
