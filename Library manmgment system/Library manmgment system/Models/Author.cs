using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Author
    {
        public int Id { get; set; }

        public string AuthorCode { get; set; }
        public string AuthorName { get; set; }
        public string AuthorSubject { get; set; }
        public string AuthorQualification { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}