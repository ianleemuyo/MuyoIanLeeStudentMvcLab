using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    public EnrollmentsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Enrollments.Include(x => x.Student).Include(x => x.Course).ToListAsync());

    public async Task<IActionResult> Create() { await LoadLists(); return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Enrollment model)
    {
        if (!ModelState.IsValid) { await LoadLists(); return View(model); }
        _context.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.Enrollments.FindAsync(id);
        if (model == null) return NotFound();
        await LoadLists(); return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Enrollment model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) { await LoadLists(); return View(model); }
        _context.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Enrollments.Include(x => x.Student).Include(x => x.Course).FirstOrDefaultAsync(x => x.Id == id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Enrollments.FindAsync(id);
        if (model != null) { _context.Enrollments.Remove(model); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadLists()
    {
        ViewBag.StudentId = new SelectList(await _context.Students.ToListAsync(), "Id", "Name");
        ViewBag.CourseId = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title");
    }
}
