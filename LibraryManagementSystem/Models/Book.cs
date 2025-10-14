using System;

namespace LibraryManagementSystem.Models
{
    // This model now perfectly matches your database table schema.
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublishedDate { get; set; }
        public string Genre { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}

