using Microsoft.AspNetCore.Mvc.Rendering;

namespace library.Models
{
    public class bookGenreViewModel
    {
        public List<book>? book { get; set; }
        public SelectList? Genres { get; set; }
        public string? bookGenre { get; set; }
        public string? SearchString { get; set; }
    }
}
