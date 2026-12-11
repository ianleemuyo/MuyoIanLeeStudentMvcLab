using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;
    public CoursesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Courses.Include(x => x.Department).ToListAsync());

    public async Task<IActionResult> Create() { await LoadLists(); return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course model)
    {
        if (!ModelState.IsValid) { await LoadLists(); return View(model); }
        _context.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.Courses.FindAsync(id);
        if (model == null) return NotFound();
        await LoadLists(); return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) { await LoadLists(); return View(model); }
        _context.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Courses.Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Courses.FindAsync(id);
        if (model != null) { _context.Courses.Remove(model); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadLists()
    {
        ViewBag.DepartmentId = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
    }
}
