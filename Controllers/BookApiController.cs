using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Models;

[Route("api/[controller]")]
[ApiController]
public class BookApiController : ControllerBase
{
    private readonly BookRepository _repo;

    public BookApiController(BookRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await _repo.GetAllAsync();
        return Ok(books);
    }

    [HttpPost] // ✅ Perbaikan: Hapus "api/books" di sini
    public async Task<IActionResult> CreateBook([FromBody] Book book)
    {
        if (book == null ||
            string.IsNullOrWhiteSpace(book.Title) ||
            string.IsNullOrWhiteSpace(book.Author) ||
            string.IsNullOrWhiteSpace(book.ISBN) ||
            book.PublicationYear <= 0 ||
            string.IsNullOrWhiteSpace(book.Genre))
        {
            return BadRequest("Semua field wajib diisi dan harus valid.");
        }

        await _repo.AddAsync(book);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }
}
