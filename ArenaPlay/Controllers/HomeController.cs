using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ArenaPlay.Models;
using ArenaPlay.Data;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var activeTournaments = await _context.Tournaments
            .Include(t => t.Participants)
            .Where(t => t.Status == TournamentStatus.Active)
            .OrderByDescending(t => t.StartDate)
            .Take(3)
            .ToListAsync();
        
        ViewBag.TotalTournaments = await _context.Tournaments.CountAsync();
        ViewBag.TotalPlayers     = await _context.Participants
            .Select(p => p.UserId)
            .Distinct()
            .CountAsync();
        ViewBag.TotalMatches     = await _context.Matches.CountAsync();

        return View(activeTournaments);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}