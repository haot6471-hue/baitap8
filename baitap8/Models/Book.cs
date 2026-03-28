using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookAPI.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; } = "";
        public string? Author { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }
    }
}