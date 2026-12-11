using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    public StudentsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Students.ToListAsync());

    public async Task<IActionResult> Create() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student model)
    {
        if (!ModelState.IsValid) { return View(model); }
        _context.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.Students.FindAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) { return View(model); }
        _context.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Students.FindAsync(id);
        if (model != null) { _context.Students.Remove(model); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
