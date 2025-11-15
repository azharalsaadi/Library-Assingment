using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Assingment.Library.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }

        //Book
        public int BookID { get; set; }
        public Book Book { get; set; }

        //Member
        public int MemberID { get; set; }
        public string Name { get; set; }
            

    }
}
