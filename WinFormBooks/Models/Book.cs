namespace BookFormApp.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = "";
    }

    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; } = "";
        public string? Author { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }
    }
}