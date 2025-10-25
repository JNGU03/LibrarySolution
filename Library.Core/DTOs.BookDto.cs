using System.ComponentModel.DataAnnotations;
using Library.Core.Entities;

namespace Library.Core.DTOs;

public class BookDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = default!;

    [Required, StringLength(120)]
    public string Author { get; set; } = default!;

    [Range(0, 3000)]
    public int Year { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public Book ToEntity() => new Book
    {
        Title = Title.Trim(),
        Author = Author.Trim(),
        Year = Year,
        Description = string.IsNullOrWhiteSpace(Description) ? null : Description!.Trim()
    };
}
