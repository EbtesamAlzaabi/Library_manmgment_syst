using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Library
    {
        public int Id { get; set; }

        public string LibraryName { get; set; }
        public string LibraryAddress { get; set; }
        public string ContactNo { get; set; }

        public ICollection<Book> Books { get; set; }

        public Admin Admin { get; set; }
    }
}
