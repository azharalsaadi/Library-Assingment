using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Library_Assingment.Library.Models
{
    public class Author
    {
        [Key]
        public int AuthorID { get; set; }
        public string Name { get; set; }
        public string Nationality { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();

    }
}
