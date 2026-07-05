using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Admin
    {
        public int Id { get; set; }

        public string AdminName { get; set; }
        public string ContactNo { get; set; }

        public int LibraryId { get; set; }
        public Library Library { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
