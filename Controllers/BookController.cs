using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Models; // ✅ Tambahkan ini agar model Book dikenali

public class BookController : Controller
{
    private readonly BookRepository _repo;

    public BookController(BookRepository repo) => _repo = repo;

    public async Task<IActionResult> Index()
    {
        var books = await _repo.GetAllAsync();
        return View(books);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        Console.WriteLine($"DEBUG: Title = {book.Title}");
        Console.WriteLine($"DEBUG: Author = {book.Author}");
        Console.WriteLine($"DEBUG: ISBN = {book.ISBN}");
        Console.WriteLine($"DEBUG: Year = {book.PublicationYear}");
        Console.WriteLine($"DEBUG: Genre = {book.Genre}");

        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine("Validation error: " + error.ErrorMessage);
            }

            return View(book);
        }

        await _repo.AddAsync(book);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book); // buka Views/Book/Edit.cshtml
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        await _repo.UpdateAsync(book);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        await _repo.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}
