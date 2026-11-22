namespace MoviesApi.Models
{
    public class MovieDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string? PosterUrl { get; set; }

        public int RuntimeMinutes { get; set; }

        public DateTime ReleaseDate { get; set; }

        public string Genre { get; set; } = "";

        public string AudienceRating { get; set; } = "";
    }
}