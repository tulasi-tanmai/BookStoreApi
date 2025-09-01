using System.Collections.Generic;
using System.Linq;


public class BookService
{
    private readonly List<Book> _books = new();

    public IEnumerable<Book> GetAll() => _books;
    public Book GetById(int id) => _books.FirstOrDefault(b => b.Id == id);
    public void Add(Book book) => _books.Add(book);
    public void Update(Book book)
    {
        var index = _books.FindIndex(b => b.Id == book.Id);
        if (index != -1) _books[index] = book;
    }
    public void Delete(int id)
    {
        var book = GetById(id);
        if (book != null) _books.Remove(book);
    }
    public IEnumerable<Book> GetByAuthor(int authorId) =>
        _books.Where(b => b.AuthorId == authorId);
}
