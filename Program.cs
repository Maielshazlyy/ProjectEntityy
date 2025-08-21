using Day2Entity.Data;
using Day2Entity.Models;

namespace Day2Entity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();
            while (true)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Edit");
                Console.WriteLine("3. Delete");
                Console.WriteLine("4. Display");
                Console.WriteLine("0. Exit");


                Console.Write("Choose: ");
                var choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        Console.WriteLine("1. Employee 2. Department 3. Project");
                        var addChoice = Console.ReadLine();
                        if (addChoice == "1") AddEmployee();
                        else if (addChoice == "2") AddDepartment();
                        else if (addChoice == "3") AddProject();
                        break;


                    case "2":
                        Console.WriteLine("1. Employee 2. Department 3. Project");
                        var editChoice = Console.ReadLine();
                        if (editChoice == "1") EditEmployee();
                        else if (editChoice == "2") EditDepartment();
                        else if (editChoice == "3") EditProject();
                        break;


                    case "3":
                        Console.WriteLine("1. Employee 2. Department 3. Project");
                        var delChoice = Console.ReadLine();
                        if (delChoice == "1") DeleteEmployee();
                        else if (delChoice == "2") DeleteDepartment();
                        else if (delChoice == "3") DeleteProject();
                        break;


                    case "4":
                        Console.WriteLine("1. Employee 2. Department 3. Project");
                        var dispChoice = Console.ReadLine();
                        if (dispChoice == "1") DisplayEmployees();
                        else if (dispChoice == "2") DisplayDepartments();
                        else if (dispChoice == "3") DisplayProjects();
                        break;


                    case "0": return;
                }
            }
        
                void AddEmployee()
                {
                    Console.Write("First name: ");
                    var fn = Console.ReadLine() ?? string.Empty;
                    Console.Write("Last name: ");
                    var ln = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine("Position: ");
                string position = Console.ReadLine();
                    context.Employees.Add(new Employee { FirstName = fn, LastName = ln,Position=position });
                    context.SaveChanges();
                }
                void AddDepartment()
                {
                    Console.Write("Department name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    context.Departments.Add(new Department { Name = name });
                    context.SaveChanges();
                }


                void AddProject()
                {
                    Console.Write("Project name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    context.Projects.Add(new Project { Name = name });
                    context.SaveChanges();
                }
               void EditEmployee()
                {
                DisplayEmployees();
                Console.Write("Enter Employee ID: ");
                int id = int.Parse(Console.ReadLine()!);
                var emp = context.Employees.Find(id);
                if (emp != null)
                {
                    Console.Write("New First name: ");
                    emp.FirstName = Console.ReadLine() ?? emp.FirstName;
                    Console.Write("New Last name: ");
                    emp.LastName = Console.ReadLine() ?? emp.LastName;
                    context.SaveChanges();
                }
               }
  
            void EditDepartment()
            {
                DisplayDepartments();
                Console.Write("Enter Department ID: ");
                int id = int.Parse(Console.ReadLine()!);
                var dept = context.Departments.Find(id);
                if (dept != null)
                {
                    Console.Write("New name: ");
                    dept.Name = Console.ReadLine() ?? dept.Name;
                    context.SaveChanges();
                }
            }

            void EditProject()
        {
            DisplayProjects();
            Console.Write("Enter Project ID: ");
            int id = int.Parse(Console.ReadLine()!);
            var proj = context.Projects.Find(id);
            if (proj != null)
            {
                Console.Write("New name: ");
                proj.Name = Console.ReadLine() ?? proj.Name;
                context.SaveChanges();
            }
        }

        void DeleteEmployee()
        {
                if (!context.Employees.Any())
                {
                    Console.WriteLine("No Employees found.");
                    return;
                }
                DisplayEmployees();
                
            Console.Write("Enter Employee ID: ");
            int id = int.Parse(Console.ReadLine()!);
            var emp = context.Employees.Find(id);
                if (emp == null)
                {
                    Console.WriteLine($"Employee with Id {emp} not found.");
                    return;
                }
                
           if (emp != null) { context.Employees.Remove(emp); context.SaveChanges(); }
        }
        void DeleteDepartment()
        {
                if (!context.Departments.Any())
                {
                    Console.WriteLine("No Departments found.");
                    return;
                }
                DisplayDepartments();
            Console.Write("Enter Department ID: ");
            int id = int.Parse(Console.ReadLine()!);
            var dept = context.Departments.Find(id);
                if (dept == null)
                {
                    Console.WriteLine($" Department with Id {dept} not found.");
                    return;
                }
                if (dept != null) { context.Departments.Remove(dept); context.SaveChanges(); }
        }
        void DeleteProject()
        {
                if (!context.Projects.Any())
                {
                    Console.WriteLine("No Project found.");
                    return;
                }
                DisplayProjects();
            Console.Write("Enter Project ID: ");
            int id = int.Parse(Console.ReadLine()!);
            var proj = context.Projects.Find(id);
                if (proj == null)
                {
                    Console.WriteLine($" Department with Id {proj} not found.");
                    return;
                }
                if (proj != null) { context.Projects.Remove(proj); context.SaveChanges(); }
        }
        void DisplayEmployees()
        {
                if (!context.Employees.Any())
                {
                    Console.WriteLine("No Employees found To Display.");
                    return;
                }
                foreach (var e in context.Employees)
                Console.WriteLine($"{e.EmployeeId}: {e.FirstName} {e.LastName}");
        }


        void DisplayDepartments()
        {
                if (!context.Departments.Any())
                {
                    Console.WriteLine("No Departments found To Display.");
                    return;
                }
                foreach (var d in context.Departments)
                Console.WriteLine($"{d.DepartmentId}: {d.Name}");
        }
        void DisplayProjects()
        {
                if (!context.Projects.Any())
                {
                    Console.WriteLine("No Project found To Display.");
                    return;
                }
                foreach (var p in context.Projects)
                Console.WriteLine($"{p.ProjectId}: {p.Name}");
        }
    }
  }
}



