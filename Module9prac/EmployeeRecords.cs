using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9
{
    internal class EmployeeRecords
    {
        List<Employee> employees_;

        public EmployeeRecords()
        {
            employees_ = new List<Employee>();
        }

        public void Add(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException();
            }

            employees_.Add(employee);
        }

        public void Remove(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException();
            }

            employees_.Remove(employee);
        }

        public void UpdateEmployeeSalary(string fullName, uint newSalary)
        {
            if (fullName == null)
            {
                throw new ArgumentNullException();
            }

            Employee e = employees_.Find(employee => employee.FullName == fullName);

            if (e == null) return;
            e.Salary = newSalary;
        }
        public void SearchEmployees(string searchTerm)
        {
            if (searchTerm == null)
            {
                throw new ArgumentNullException();
            }
            var results = employees_.Where(employee => employee.FullName.Contains(searchTerm) ||
                                                       employee.Position.ToString().Contains(searchTerm) ||
                                                       employee.Email.Contains(searchTerm));
            Console.WriteLine("Search results for \"" + searchTerm + "\":");
            foreach (var employee in results)
            {
                Console.WriteLine(employee);
            }
        }
        public void SortEmployees(string sortBy)
        {
            if (sortBy == null)
            {
                throw new ArgumentNullException();
            }

            Console.WriteLine("Sorting by " + sortBy);
            switch (sortBy.ToLower())
            {
                case "name":
                    employees_ = employees_.OrderBy(employee => employee.FullName).ToList();
                    break;
                case "position":
                    employees_ = employees_.OrderBy(employee => employee.Position).ToList();
                    break;
                case "salary":
                    employees_ = employees_.OrderBy(employee => employee.Salary).ToList();
                    break;
                case "email":
                    employees_ = employees_.OrderBy(employee => employee.Email).ToList();
                    break;
                default:
                    Console.WriteLine("Invalid sort criteria.");
                    break;
            }
        }

        public IEnumerator<Employee> GetEnumerator()
        {
            for (int i = 0; i < employees_.Count; i++)
            {
                yield return employees_[i];
            }
        }
    }
}
