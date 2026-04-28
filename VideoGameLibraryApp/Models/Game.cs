using System.ComponentModel.DataAnnotations;

namespace VideoGameLibraryApp.Models
{
    public class Game
    {
        public int GameId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Game Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        [Display(Name = "Platform")]
        public string Platform { get; set; } = string.Empty;

        [Range(1, 10)]
        public int Rating { get; set; }

        [Display(Name = "Release Year")]
        [Range(1980, 2100)]
        public int ReleaseYear { get; set; }

        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        public Genre? Genre { get; set; }
    }
}