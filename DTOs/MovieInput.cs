using System.ComponentModel.DataAnnotations;

namespace MovieDirectoryAsync.DTOs
{
    public class MovieInput
    {
        [Required(ErrorMessage = "Movie title is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50)]
        public string Genre { get; set; } = "";

        [Range(1888, 2100,
            ErrorMessage = "Enter a valid release year.")]
        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [StringLength(1000)]
        public string Description { get; set; } = "";
    }
}