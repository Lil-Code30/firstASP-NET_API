using firstASP_API.Models;
using Microsoft.AspNetCore.Mvc;


namespace firstASP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "Clean Code", YearPublished = 2008, Author = "Robert C. Martin" },
            new Book { Id = 2, Title = "The Pragmatic Programmer", YearPublished = 1999, Author = "Andrew Hunt & David Thomas" },
            new Book { Id = 3, Title = "Design Patterns", YearPublished = 1994, Author = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides" },
            new Book { Id = 4, Title = "Refactoring", YearPublished = 1999, Author = "Martin Fowler" },
            new Book { Id = 5, Title = "Introduction to Algorithms", YearPublished = 1990, Author = "Thomas H. Cormen et al." },
            new Book { Id = 6, Title = "Code Complete", YearPublished = 1993, Author = "Steve McConnell" },
            new Book { Id = 7, Title = "You Don't Know JS", YearPublished = 2015, Author = "Kyle Simpson" },
            new Book { Id = 8, Title = "Cracking the Coding Interview", YearPublished = 2015, Author = "Gayle Laakmann McDowell" },
            new Book { Id = 9, Title = "Deep Work", YearPublished = 2016, Author = "Cal Newport" },
            new Book { Id = 10, Title = "Atomic Habits", YearPublished = 2018, Author = "James Clear" },
            new Book { Id = 11, Title = "The Clean Coder", YearPublished = 2011, Author = "Robert C. Martin" },
            new Book { Id = 12, Title = "Soft Skills", YearPublished = 2014, Author = "John Sonmez" },
            new Book { Id = 13, Title = "The Mythical Man-Month", YearPublished = 1975, Author = "Frederick P. Brooks Jr." },
            new Book { Id = 14, Title = "The Art of Computer Programming", YearPublished = 1968, Author = "Donald E. Knuth" },
            new Book { Id = 15, Title = "Working Effectively with Legacy Code", YearPublished = 2004, Author = "Michael Feathers" },
            new Book { Id = 16, Title = "The Phoenix Project", YearPublished = 2013, Author = "Gene Kim, Kevin Behr, George Spafford" },
            new Book { Id = 17, Title = "The DevOps Handbook", YearPublished = 2016, Author = "Gene Kim et al." },
            new Book { Id = 18, Title = "Patterns of Enterprise Application Architecture", YearPublished = 2002, Author = "Martin Fowler" },
            new Book { Id = 19, Title = "The Lean Startup", YearPublished = 2011, Author = "Eric Ries" },
            new Book { Id = 20, Title = "Sprint", YearPublished = 2016, Author = "Jake Knapp" }
        };

        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null)
            {
                return BadRequest();
            }

            books.Add(newBook);

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            
            if (book == null) return NotFound();

            book.Id = updatedBook.Id;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null) return NotFound();

            books.Remove(book);

            return NoContent();
        }
    }
}
