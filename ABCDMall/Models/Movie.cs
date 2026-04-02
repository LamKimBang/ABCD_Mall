using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public string MovieName { get; set; } = null!;

    public int GenreId { get; set; }

    public string MoviePremise { get; set; } = null!;

    public TimeOnly MovieDuration { get; set; }

    public string MoviePoster { get; set; } = null!;

    public virtual Genre Genre { get; set; } = null!;

    public virtual ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}
