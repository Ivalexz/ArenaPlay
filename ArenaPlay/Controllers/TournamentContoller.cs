using Microsoft.AspNetCore.Mvc;
using ArenaPlay.Data;
using ArenaPlay.Models;
using ArenaPlay.ViewModels.Tournaments;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

public class TournamentController : Controller
{
    private readonly ApplicationDbContext _context;

    public TournamentController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index(string? search, TournamentStatus? status, TimeControl? timeControl)
    {
        var query = _context.Tournaments
            .Include(t => t.Participants)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Name.Contains(search));

        if (status.HasValue)
            query = query.Where(t => t.Status == status);

        if (timeControl.HasValue)
            query = query.Where(t => t.TimeControl == timeControl);
        
        ViewBag.Search= search;
        ViewBag.Status= status;
        ViewBag.TimeControl = timeControl;

        var tournaments = await query
            .OrderByDescending(t => t.StartDate)
            .ToListAsync();

        return View(tournaments);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
            .Include(t => t.Matches)
            .ThenInclude(m => m.WhitePlayer)
            .Include(t => t.Matches)
            .ThenInclude(m => m.BlackPlayer)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tournament == null) return NotFound();

        var vm = new TournamentDetailsViewModel
        {
            Tournament   = tournament,
            Participants = tournament.Participants.ToList(),
            Matches      = tournament.Matches.ToList(),
            IsUserRegistered = false
        };

        return View(vm);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tournament model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Status = TournamentStatus.Await;
        _context.Tournaments.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Турнір \"{model.Name}\" створено!";
        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return NotFound();
        return View(tournament);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tournament model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        _context.Tournaments.Update(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Зміни збережено!";
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return NotFound();

        _context.Tournaments.Remove(tournament);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Турнір \"{tournament.Name}\" видалено.";
        return RedirectToAction(nameof(Index));
    }
}