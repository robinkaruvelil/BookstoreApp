using System.ComponentModel.DataAnnotations;

namespace BookstoreApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [Required, StringLength(120)]
        public string Author { get; set; } = "";

        [Range(0, 1000)]
        public decimal Price { get; set; }
    }
}
