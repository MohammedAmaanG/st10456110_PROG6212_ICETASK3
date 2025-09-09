using System;
using System.ComponentModel.DataAnnotations;

namespace BookLibrary
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Mystery,
        SciFi,
        Other
    }

    public enum Status
    {
        Available,
        Borrowed
    }

    public class Book
    {
        [Required(ErrorMessage = "ID is required")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Author must be between 1 and 50 characters")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "ISBN must be 10 or 13 digits")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [EnumDataType(typeof(Genre), ErrorMessage = "Invalid Genre")]
        public Genre Genre { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [EnumDataType(typeof(Status), ErrorMessage = "Status must be Available or Borrowed")]
        public Status Status { get; set; }
    }
}