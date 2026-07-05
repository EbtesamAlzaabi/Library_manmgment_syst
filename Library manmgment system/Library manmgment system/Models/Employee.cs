using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_manmgment_system.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string EmpName { get; set; }
        public string Designation { get; set; }
        public string MobileNo { get; set; }

        public int AdminId { get; set; }
        public Admin Admin { get; set; }

        public ICollection<IssueReceive> IssueReceives { get; set; }

        public ICollection<Request> Requests { get; set; }
    }
}
