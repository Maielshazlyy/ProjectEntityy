using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Entity.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Position { get; set; } 

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; } //reference

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
