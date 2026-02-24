using LibraryApp.Data;
using LibraryApp.Models;
using System;
using System.Linq;

namespace LibraryApp
{
    public static class DbInitializer
    {
        public static void Initialize(LibraryContext context)
        {
            context.Database.EnsureCreated();

            if (context.Authors.Any())
                return;

            var authors = new Author[]
            {
                new Author { FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
                new Author { FirstName = "Федор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" },
                new Author { FirstName = "Джоан", LastName = "Роулинг", BirthDate = new DateTime(1965, 7, 31), Country = "Великобритания" }
            };

            foreach (var author in authors)
                context.Authors.Add(author);

            var genres = new Genre[]
            {
                new Genre { Name = "Роман", Description = "Большое эпическое произведение" },
                new Genre { Name = "Фэнтези", Description = "Жанр с магическими элементами" },
                new Genre { Name = "Детектив", Description = "Произведение о расследовании преступлений" }
            };

            foreach (var genre in genres)
                context.Genres.Add(genre);

            context.SaveChanges();
        }
    }
}