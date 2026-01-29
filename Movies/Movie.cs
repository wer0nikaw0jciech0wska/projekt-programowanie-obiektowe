namespace project.Movies;


public class Movie
{
    public int ID { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; }

}

public class MyCollection
{
    public int ID { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; }
    public int? Rate { get; set; }
    public string Adres { get; set; }
    public string DataZwrotu { get; set; }
    public string Status { get; set; }
}

public class WantToWatch
{
    public int ID { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; }
}
