using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace library.Models;

public class book
{
    public int Id { get; set; }
    public string? Title { get; set; }
    [DataType(DataType.Date)]
    public string Author { get; set; }
    public string? Genre { get; set; }
    public decimal Price { get; set; }
    public string? Rating { get; set; }

}

