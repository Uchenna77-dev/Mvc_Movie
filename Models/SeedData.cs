using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Rating = "R",
                    Price = 7.99M
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Rating = "R",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Rating = "R",
                    Price = 9.99M
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Rating = "R",
                    Price = 3.99M
                },
                new Movie
                {
                    Title = "Thor",
                    ReleaseDate = DateTime.Parse("2011-05-06"),
                    Genre = "Action/Fantasy",
                    Rating = "PG-13",
                    Price = 12.99M
                },
                new Movie
                {
                    Title = "The Hitman's Bodyguard",
                    ReleaseDate = DateTime.Parse("2017-08-18"),
                    Genre = "Action/Comedy",
                    Rating = "R",
                    Price = 8.50M
                },
                new Movie
                {
                    Title = "Snow White and the Huntsman",
                    ReleaseDate = DateTime.Parse("2012-06-01"),
                    Genre = "Fantasy/Adventure",
                    Rating = "PG-13",
                    Price = 6.75M
                },
                new Movie
                {
                    Title = "The Fast and the Furious",
                    ReleaseDate = DateTime.Parse("2001-06-22"),
                    Genre = "Action/Crime",
                    Rating = "PG-13",
                    Price = 5.99M
                },
                new Movie
                {
                    Title = "Heads of State",
                    ReleaseDate = DateTime.Parse("2024-07-05"),
                    Genre = "Political Comedy",
                    Rating = "PG-13",
                    Price = 10.99M
                }
            );
            context.SaveChanges();
        }
    }
}