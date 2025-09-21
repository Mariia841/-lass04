using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Сlass04
{
    
    internal class MusicDbAppDbContext : DbContext
    {
        private readonly string connectionString;

        public MusicDbAppDbContext()
        {
            
            connectionString = ConfigurationManager.ConnectionStrings["MusicDBConnection"]?.ConnectionString
                               ?? throw new InvalidOperationException("Connection string 'MusicDBConnection' not found.");

          
            this.Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer(connectionString);
        }

        
        public DbSet<Band> Bands { get; set; }
        public DbSet<Country> Countries { get; set; } 
        public DbSet<Album> Albums { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<Category> Categories { get; set; }
    }

   
    public class Band
    {
        public int Id { get; set; }
        public string Name { get; set; }

        
        public int CountryID { get; set; } 
        public Country Country { get; set; }

        
        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }

 
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }

  
        public ICollection<Band> Bands { get; set; } = new List<Band>();
    }

  
    public class Album
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseYear { get; set; }

        
        public int BandID { get; set; } 
        public Band Band { get; set; }

        public int GenreID { get; set; } 
        public Genre Genre { get; set; }

       
        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }

   
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }

        
        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }

    
    public class Track
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TimeSpan Duration { get; set; }

        
        public int AlbumID { get; set; } 
        public Album Album { get; set; }
    }

    
    public class Playlist
    {
        public int Id { get; set; }
        public string Name { get; set; }

       
        public int CategoryID { get; set; } 
        public Category Category { get; set; }
    }

    
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
    }
}
