using BookStore.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Models
{
    public class Book
    {
        public int ID { get; init; }
        public string ? Name { get; set; }
        public string ? Author { get; set; }
        List<Genre> Genres { get; set; } = new List<Genre>();
        public DateOnly DatePubliation { get; set; }
        public decimal Price { get; set; }
    }
}
