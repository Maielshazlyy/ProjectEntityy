using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Entity.Models
{
   public class Project
    {
        public int ProjectId { get; set; }

        public string Name { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
