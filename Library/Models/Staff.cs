using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Assingment.Library.Models
{
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string ContactInfo { get; set; }

        //Branch
        public int BranchID { get; set; }
        public Branch Branch { get; set; }
    }
}
