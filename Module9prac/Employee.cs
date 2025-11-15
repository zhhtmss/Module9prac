using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9
{
    enum EmployeePositions
    {
        Worker, Manager, Director, Accountant
    }
    internal class Employee
    {
        public string FullName {  get; set; }
        public EmployeePositions Position { get; set; }
        public uint Salary { get; set; }
        public string Email { get; set; }

        public Employee(string fullName,
                        EmployeePositions position,
                        uint salary,
                        string email)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            Email = email;
        }

        public override string ToString()
        {
            return $"{FullName} - {Position} - {Salary} - {Email}";
        }
    }
}
