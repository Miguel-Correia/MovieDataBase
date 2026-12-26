namespace MovieDataBase.Models;

public class TmdbSearchResult<T>
{
    public int Page { get; set; }
    public List<T> Results { get; set; } = [];
    public int Total_Results { get; set; }
}

public class MovieSummary
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Release_Date { get; set; }
    public string? Poster_Path { get; set; }
    public double Vote_Average { get; set; }
}

public class TvSummary
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? First_Air_Date { get; set; }
    public string? Poster_Path { get; set; }
    public double Vote_Average { get; set; }
}

public class MovieDetails
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Overview { get; set; }
    public string? Release_Date { get; set; }
    public string? Poster_Path { get; set; }
    public string? Backdrop_Path { get; set; }
    public double Vote_Average { get; set; }
    public int Runtime { get; set; }
    public List<Genre> Genres { get; set; } = [];
    public string? Imdb_Id { get; set; }
}

public class TvDetails
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Overview { get; set; }
    public string? First_Air_Date { get; set; }
    public string? Poster_Path { get; set; }
    public string? Backdrop_Path { get; set; }
    public double Vote_Average { get; set; }
    public int Number_Of_Seasons { get; set; }
    public int Number_Of_Episodes { get; set; }
    public List<Genre> Genres { get; set; } = [];
}

public class Genre
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
