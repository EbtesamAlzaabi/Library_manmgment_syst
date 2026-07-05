using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class IssueReceive
    {
        public int Id { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
