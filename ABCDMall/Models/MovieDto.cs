namespace ABCDMall.Models
{
    public class MovieDto
    {
        public int MovieId { get; set; }

        public string MovieName { get; set; } = null!;

        public int GenreId { get; set; }

        public string MoviePremise { get; set; } = null!;

        public TimeOnly MovieDuration { get; set; }

        public string MoviePoster { get; set; } = null!;
        // Phương thức chuyển đổi từ Movie sang MovieViewModel
        /*public static MovieDto FromMovie(Movie movie)
        {
            return new MovieDto
            {
                // Ánh xạ các thuộc tính khác...
                MovieDuration = movie.MovieDuration.ToTimeSpan()
            };
        }

        // Phương thức chuyển đổi ngược lại nếu cần
        public Movie ToMovie()
        {
            return new Movie
            {
                // Ánh xạ các thuộc tính khác...
                MovieDuration = TimeOnly.FromTimeSpan(this.MovieDuration)
            };
        }*/
    }
    public static class TimeOnlyExtensions
    {
        public static TimeSpan ToTimeSpan(this TimeOnly time)
        {
            return new TimeSpan(time.Hour, time.Minute, time.Second);
        }
    }

}
