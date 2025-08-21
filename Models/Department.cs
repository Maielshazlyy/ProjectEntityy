using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Entity.Models
{
    public class Department
    {

        public int DepartmentId { get; set; }
        public string Name { get; set; } 
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
