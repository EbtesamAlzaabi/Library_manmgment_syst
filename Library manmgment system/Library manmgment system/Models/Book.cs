using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Book
    {
        public int Id { get; set; }

        public decimal BookPrice { get; set; }
        public string BookStatus { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }

        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }

        public int LibraryId { get; set; }
        public Library Library { get; set; }

        public ICollection<IssueReceive> IssueReceives { get; set; }
    }
}