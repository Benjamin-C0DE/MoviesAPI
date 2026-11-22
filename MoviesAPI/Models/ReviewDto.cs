
namespace MoviesApi.Models
{
    public class ReviewDto
    {
        public int Rating { get; set; }

        public string Description { get; set; } = "";

        public string Reviewer { get; set; } = "";

        public DateTime CreatedDate { get; set; }
    }
}
