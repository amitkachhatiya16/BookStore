using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class BooksDto
    {
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required DateOnly PublishedDate { get; set; }
        public string? Genre { get; set; }
        public required decimal Price { get; set; }
        public required string ISBN { get; set; }
    }
}
