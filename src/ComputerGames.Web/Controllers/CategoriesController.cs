using ComputerGames.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerGames.Web.Controllers;

public class CategoriesController(ComputerGamesDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(x => x.CatalogItems).OrderBy(x => x.Name).ToListAsync());
}
