namespace BookStore.Models
{
    public class RegistrationDto
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
