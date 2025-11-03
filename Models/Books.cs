namespace BookStore.Models
{
    public class Books
    {
        public int Id { get; set; }
        public  string Title { get; set; }
        public  string Author { get; set; }
        public  DateOnly PublishedDate { get; set; }
        public string? Genre { get; set; }
        public  decimal Price { get; set; }
        public  string ISBN { get; set; }
    }
}
