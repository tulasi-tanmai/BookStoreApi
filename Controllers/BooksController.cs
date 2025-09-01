using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_bookService.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    [HttpPost]
    public IActionResult Create(Book book)
    {
        if (string.IsNullOrEmpty(book.Title)) return BadRequest("Title required");
        _bookService.Add(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Book book)
    {
        var existing = _bookService.GetById(id);
        if (existing == null) return NotFound();
        _bookService.Update(book);
        return Ok(book);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound();
        _bookService.Delete(id);
        return NoContent();
    }

    [HttpGet("/authors/{authorId}/books")]
    public IActionResult GetByAuthor(int authorId) =>
        Ok(_bookService.GetByAuthor(authorId));
}
