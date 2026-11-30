using System.ComponentModel.DataAnnotations;

namespace MovieDirectoryAsync.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(50)]
        public string Genre { get; set; } = "";

        public int ReleaseYear { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? Director { get; set; }

        [Range(1, 1000)]
        [Display(Name = "Duration (Minutes)")]
        public int? DurationInMinutes { get; set; }
    }
}