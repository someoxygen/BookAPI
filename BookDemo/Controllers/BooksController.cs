using BookDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace BookDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // GET: api/<BooksController>
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = Data.ApplicationContext.Books;
            return Ok(books);
        }

        // GET api/<BooksController>/5
        [HttpGet("{id}")]
        public IActionResult GetBookById([FromRoute(Name = "id")] int id)
        {
            var book = Data.ApplicationContext.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        // POST api/<BooksController>
        [HttpPost]
        public IActionResult AddBook([FromBody] Models.Book newBook)
        {
            try
            {
                if (newBook == null)
                {
                    return BadRequest();
                }
                Data.ApplicationContext.Books.Add(newBook);
                return StatusCode(201, newBook);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<BooksController>/5
        [HttpPut("{id}")]
        public IActionResult UpdateBook([FromRoute(Name = "id")] int id, [FromBody] Models.Book updatedBook)
        {
            try
            {
                var existingBook = Data.ApplicationContext.Books.FirstOrDefault(b => b.Id == id);
                if (existingBook == null)
                {
                    return NotFound();
                }
                if (updatedBook == null || updatedBook.Id != id)
                {
                    return BadRequest();
                }
                existingBook.Title = updatedBook.Title;
                existingBook.Price = updatedBook.Price;
                return Ok(existingBook);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<BooksController>
        [HttpDelete]
        public IActionResult DeleteAllBooks()
        {
            try
            {
                Data.ApplicationContext.Books.Clear();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<BooksController>/5
        [HttpDelete("{id}")]
        public IActionResult DeleteBook([FromRoute(Name = "id")] int id)
        {
            try
            {
                var book = Data.ApplicationContext.Books.FirstOrDefault(b => b.Id == id);
                if (book == null)
                {
                    return NotFound();
                }
                Data.ApplicationContext.Books.Remove(book);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public IActionResult PatchBooks([FromRoute(Name = "id")] int id, [FromBody] JsonPatchDocument<Book> patchedBook)
        {
            var book = Data.ApplicationContext.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            patchedBook.ApplyTo(book);
            return Ok(book);
        }
    }
}
