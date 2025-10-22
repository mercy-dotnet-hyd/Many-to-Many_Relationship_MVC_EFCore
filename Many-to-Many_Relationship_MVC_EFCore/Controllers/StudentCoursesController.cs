using Many_to_Many_Relationship_MVC_EFCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

public class StudentCoursesController : Controller
{
    private readonly AppDbContext _context;

    public StudentCoursesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: StudentCourses
    public async Task<IActionResult> Index()
    {
        var studentCourses = _context.StudentCourses
            .Include(sc => sc.Student)
            .Include(sc => sc.Course);
        return View(await studentCourses.ToListAsync());
    }

    // GET: StudentCourses/Create
    public IActionResult Create()
    {
        ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name");
        ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "Title");
        return View();
    }

    // POST: StudentCourses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentCourse studentCourse)
    {
        if (ModelState.IsValid)
        {
            _context.Add(studentCourse);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Students = new SelectList(_context.Students, "StudentId", "Name", studentCourse.StudentId);
        ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "Title", studentCourse.CourseId);
        return View(studentCourse);
    }

    // GET: StudentCourses/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var studentCourse = await _context.StudentCourses
            .Include(sc => sc.Student)
            .Include(sc => sc.Course)
            .FirstOrDefaultAsync(m => m.StudentCourseId == id);

        if (studentCourse == null)
            return NotFound();

        return View(studentCourse);
    }

    // POST: StudentCourses/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var studentCourse = await _context.StudentCourses.FindAsync(id);
        _context.StudentCourses.Remove(studentCourse);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
