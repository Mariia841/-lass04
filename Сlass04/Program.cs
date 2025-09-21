namespace Сlass04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            using (var dbContext = new MusicDbAppDbContext())
            {
                Console.WriteLine("База даних успішно створена або вже існує.");

               
                var country = new Country { Name = "USA" };
                var genre = new Genre { Name = "Rock" };

                var band = new Band
                {
                    Name = "Linkin Park",
                    Country = country
                };

                var album = new Album
                {
                    Name = "Hybrid Theory",
                    Band = band,
                    Genre = genre,
                    ReleaseYear = new DateTime(2000, 10, 24)
                };

                dbContext.Countries.Add(country);
                dbContext.Genres.Add(genre);
                dbContext.Bands.Add(band);
                dbContext.Albums.Add(album);

                dbContext.SaveChanges();

                Console.WriteLine("Дані успішно додані до бази даних.");
            }
        }
    }
}