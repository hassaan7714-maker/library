
using Microsoft.AspNetCore.Mvc;
using Student_portal.Models;
using System.Diagnostics;
using WebApplication1.Models.Database;

namespace Student_portal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly LibraryDbContext _context;
        public HomeController(LibraryDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var booklist = _context.books.ToList();
            return View(booklist);
        }
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.books.Add(book);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                return View(book);
            }
            catch (Exception ex)
            {
                // temp: pass error to view via ModelState or TempData
                ModelState.AddModelError(string.Empty, "Error saving data: " + ex.Message);
                return View(book);
            }
        }

        // GET: /Book/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _context.books.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }
        public IActionResult Delete(int id)
        {
            var item = _context.books.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _context.books.Find(id);
            if (item == null) return NotFound();

            _context.books.Remove(item);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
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
}