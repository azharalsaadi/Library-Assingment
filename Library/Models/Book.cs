using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Assingment.Library.Models
{
    public class Book
    {
        [key]
        public int BookID { get; set; }
        public string Title { get; set; }

        //Author
        [ForeignKey(nameof(Author))]
        public int AuthorID { get; set; }
        public Author Author { get; set; }

        //Publisher
        [ForeignKey(nameof(Publisher))]
        public int PublisherID { get; set; }
        public Publisher Publisher { get; set; }

        //Genre
        [ForeignKey(nameof(Genre))]
        public int GenreID { get; set; }
        public Genre Genre { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();


    }
}
