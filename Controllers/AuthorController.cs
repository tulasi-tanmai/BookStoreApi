using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AuthorService _authorService;

        public AuthorsController(AuthorService authorService)
        {
            _authorService = authorService;
        }

        // GET: api/authors
        [HttpGet]
        public IActionResult GetAll()
        {
            var authors = _authorService.GetAll();
            return Ok(authors);
        }

        // GET: api/authors/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound();
            return Ok(author);
        }

        // POST: api/authors
        [HttpPost]
        public IActionResult Create([FromBody] Author author)
        {
            if (string.IsNullOrEmpty(author.Name))
                return BadRequest("Author name is required.");

            _authorService.Add(author);

            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        // PUT: api/authors/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Author author)
        {
            if (id != author.Id)
                return BadRequest("ID mismatch.");

            var existing = _authorService.GetById(id);
            if (existing == null)
                return NotFound();

            if (string.IsNullOrEmpty(author.Name))
                return BadRequest("Author name is required.");

            _authorService.Update(author);
            return Ok(author);
        }

        // DELETE: api/authors/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound();

            _authorService.Delete(id);
            return NoContent();
        }
    }
}
