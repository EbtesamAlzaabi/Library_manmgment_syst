using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Publisher
    {
        public int Id { get; set; }

        public string PublisherCode { get; set; }
        public string PublisherName { get; set; }
        public string PublisherCountry { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
