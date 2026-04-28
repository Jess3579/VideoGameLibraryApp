using System.ComponentModel.DataAnnotations;

namespace VideoGameLibraryApp.Models
{
    public class Genre
    {
        public int GenreId { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Genre Name")]
        public string GenreName { get; set; } = string.Empty;

        public ICollection<Game> Games { get; set; } = new List<Game>();
    }
}