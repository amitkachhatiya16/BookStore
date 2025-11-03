using BookStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace BookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        string cs = Connect.Cstring;

        [HttpPost]
        [Route("AddBook")]
        public IActionResult CreateBook(BooksDto booksDto)
        {

            using( var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();


                using (var cmd = new SqlCommand("INSERT INTO Books" +
                    "(title, author, publishedDate, genre, price, isbn)" +
                    "VALUES (@title, @author, @publishedDate, @genre, @price, @isbn)",sqlcn))
                {
                    cmd.Parameters.AddWithValue("@title", booksDto.Title);
                    cmd.Parameters.AddWithValue("@author", booksDto.Author);
                    cmd.Parameters.AddWithValue("@publishedDate", booksDto.PublishedDate.ToDateTime(TimeOnly.MinValue));
                    cmd.Parameters.AddWithValue("@genre", booksDto.Genre);
                    cmd.Parameters.AddWithValue("@price", booksDto.Price);
                    cmd.Parameters.AddWithValue("@isbn", booksDto.ISBN);

                    cmd.ExecuteNonQuery();
                }
            }

            return Ok(new { message = "book added" });
        }

        [HttpGet]
        [Route("AllBooks")]
        public IActionResult GetAllBooks()
        {
            List<Books> books = new List<Books>();

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();

                using (var cmd = new SqlCommand("select * from Books",sqlcn))
                {
                    using(var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Books book = new()
                            {
                                Id = rd.GetInt32(0),
                                Title = rd.GetString(1),
                                Author = rd.GetString(2),
                                PublishedDate = DateOnly.FromDateTime(rd.GetDateTime(3)),
                                Genre = rd.GetString(4),
                                Price = rd.GetDecimal(5),
                                ISBN = rd.GetString(6)
                            };

                            books.Add(book);

                        }
                    }
                }

            }

                return Ok(books);
        }

        [HttpGet("BookNo./{id}")]
        public IActionResult GetBookById(int id)
        {

            Books book = new Books();

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();

                using(var cmd = new SqlCommand("SELECT * from Books where id = @id", sqlcn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            book.Id = rd.GetInt32(0);
                            book.Title = rd.GetString(1);
                            book.Author = rd.GetString(2);
                            book.PublishedDate = DateOnly.FromDateTime(rd.GetDateTime(3));
                            book.Genre = rd.GetString(4);
                            book.Price = rd.GetDecimal(5);
                            book.ISBN = rd.GetString(6);
                        }
                        else
                        {
                            return NotFound();
                        }
                    }
                }

            }

            return Ok(book);
        }

        [HttpPut("UpdateBook/{id}")]
        public IActionResult UpdateBookbyId(int id, Books book)
        {

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();

                using (var cmd = new SqlCommand("UPDATE Books SET title=@title, author=@author, publishedDate=@publishedDate, genre=@genre, price=@price, isbn=@isbn where id=@id" , sqlcn))
                {
                    cmd.Parameters.AddWithValue("@title", book.Title);
                    cmd.Parameters.AddWithValue("@author", book.Author);
                    cmd.Parameters.AddWithValue("@publishedDate", book.PublishedDate);
                    cmd.Parameters.AddWithValue("@genre", book.Genre);
                    cmd.Parameters.AddWithValue("@price", book.Price);
                    cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
                return Ok();
        }

        [HttpDelete("DeleteBook/{id}")]

        public IActionResult DeletBookById(int id)
        {

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Books WHERE id=@id", sqlcn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
                return Ok();
        }


    }
}
