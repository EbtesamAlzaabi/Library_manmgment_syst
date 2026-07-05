using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        public string VendorCode { get; set; }
        public string ContactNo { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
