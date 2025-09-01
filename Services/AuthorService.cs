using System.Collections.Generic;
using System.Linq;


public class AuthorService
{
    // In-memory list to store authors
    private readonly List<Author> _authors = new();

    // Retrieve all authors
    public IEnumerable<Author> GetAll() => _authors;

    // Retrieve author by ID
    public Author GetById(int id) => _authors.FirstOrDefault(a => a.Id == id);

    // Add a new author
    public void Add(Author author)
    {
        // Assign unique ID if needed
        if (_authors.Count == 0)
            author.Id = 1;
        else
            author.Id = _authors.Max(a => a.Id) + 1;

        _authors.Add(author);
    }

    // Update an existing author
    public void Update(Author author)
    {
        var index = _authors.FindIndex(a => a.Id == author.Id);
        if (index != -1)
            _authors[index] = author;
    }

    // Delete an author by ID
    public void Delete(int id)
    {
        var author = GetById(id);
        if (author != null)
            _authors.Remove(author);
    }
}
