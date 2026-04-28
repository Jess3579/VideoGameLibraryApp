using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VideoGameLibraryApp.Models;

namespace VideoGameLibraryApp.Data
{
    public class VideoGameLibraryAppContext : DbContext
    {
        public VideoGameLibraryAppContext(DbContextOptions<VideoGameLibraryAppContext> options)
            : base(options)
        {
        }

        public DbSet<VideoGameLibraryApp.Models.Game> Game { get; set; } = default!;
        public DbSet<VideoGameLibraryApp.Models.Genre> Genre { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { GenreId = 1, GenreName = "Action" },
                new Genre { GenreId = 2, GenreName = "Adventure" }
            );

            modelBuilder.Entity<Game>().HasData(
                new Game
                {
                    GameId = 1,
                    Title = "Minecraft",
                    Platform = "PC",
                    Rating = 10,
                    ReleaseYear = 2011,
                    GenreId = 2
                },
                new Game
                {
                    GameId = 2,
                    Title = "Call of Duty",
                    Platform = "PlayStation",
                    Rating = 8,
                    ReleaseYear = 2020,
                    GenreId = 1
                }
            );
        }
    }
}
