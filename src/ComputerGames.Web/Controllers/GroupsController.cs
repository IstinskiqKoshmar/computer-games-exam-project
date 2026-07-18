using ComputerGames.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerGames.Web.Controllers;

public class GroupsController(ComputerGamesDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.TopicGroups.Include(x => x.CatalogItems).OrderBy(x => x.Name).ToListAsync());
}
