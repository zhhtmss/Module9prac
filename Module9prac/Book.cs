using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9prac
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        public int Id { get; set; }

        public Book(string title, string author, string genre, int year, int id)
        {
            Title = title;
            Author = author;
            Genre = genre;
            Year = year;
            Id = id;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Назва: {Title} | Автор: {Author} | Жанр: {Genre} | Рік: {Year}";
        }
    }
}
