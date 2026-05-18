using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Models;

namespace OnlineCourses.MVC.Controllers;

public class InstructorsController : Controller
{
    private readonly OnlineCoursesContext _context;

    public InstructorsController(OnlineCoursesContext context)
    {
        _context = context;
    }

    // GET: Instructors
    public async Task<IActionResult> Index()
    {
        return View(await _context.Instructors.AsNoTracking().ToListAsync());
    }

    // GET: Instructors/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var instructor = await _context.Instructors
            .Include(i => i.Courses)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (instructor == null) return NotFound();
        return View(instructor);
    }

    // GET: Instructors/Create
    public IActionResult Create() => View();

    // POST: Instructors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email")] InstructorModel instructor)
    {
        if (ModelState.IsValid)
        {
            _context.Add(instructor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(instructor);
    }

    // GET: Instructors/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null) return NotFound();
        return View(instructor);
    }

    // POST: Instructors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email")] InstructorModel instructor)
    {
        if (id != instructor.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(instructor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Instructors.AnyAsync(e => e.Id == instructor.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(instructor);
    }

    // GET: Instructors/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var instructor = await _context.Instructors.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (instructor == null) return NotFound();
        return View(instructor);
    }

    // POST: Instructors/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor != null)
        {
            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
