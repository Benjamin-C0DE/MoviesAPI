using Dapper;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Models;
using System.Data;

namespace MoviesApi.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IDbConnection _db;

        public MoviesController(IDbConnection db)
        {
            _db = db;
        }

        // Get all movies
        [HttpGet]
        public async Task<IActionResult> GetMovies()
        {
            string sql = @"
                SELECT
                    m.Id,
                    m.Title,
                    m.PosterUrl,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    g.Title AS Genre,
                    ar.Title AS AudienceRating
                FROM Movie m
                INNER JOIN Genre g
                    ON g.Id = m.GenreId
                INNER JOIN AudienceRating ar
                    ON ar.Id = m.AudienceRatingId";

            var movies =
                await _db.QueryAsync<MovieDto>(sql);

            return Ok(movies);
        }

        // Get movie by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id)
        {
            string movieSql = @"
                SELECT
                    m.Id,
                    m.Title,
                    m.Synopsis,
                    m.PosterUrl,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    g.Title AS Genre,
                    ar.Title AS AudienceRating
                FROM Movie m
                INNER JOIN Genre g
                    ON g.Id = m.GenreId
                INNER JOIN AudienceRating ar
                    ON ar.Id = m.AudienceRatingId
                WHERE m.Id = @Id";

            var movie =
                await _db.QueryFirstOrDefaultAsync<MovieDetailsDto>(
                    movieSql,
                    new { Id = id });

            if (movie == null)
            {
                return NotFound();
            }

            string reviewSql = @"
                SELECT
                    Rating,
                    Description,
                    AuthorName AS Reviewer,
                    CreatedDate
                FROM CriticReview
                WHERE
                    MovieId = @Id
                    AND IsPublished = 1";

            var reviews =
                await _db.QueryAsync<ReviewDto>(
                    reviewSql,
                    new { Id = id });

            movie.Reviews = reviews.ToList();

            return Ok(movie);
        }
    }
}
