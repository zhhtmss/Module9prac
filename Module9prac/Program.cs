using Module9prac;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Module9
{
    internal class Program
    {
        static void PrintEmployees(EmployeeRecords employeeRecords)
        {
            foreach(Employee employee in employeeRecords)
            {
                Console.WriteLine(employee + "\n");
                
            }
        }

        static void PrintBooks(BookManager bookManager)
        {
            foreach (Book book in bookManager)
            {
                Console.WriteLine(book + "\n");
            }
        }
        static void Main(string[] args)
        {
            EmployeeRecords employeeRecords = new EmployeeRecords();
            Employee employee = new Employee("Andrii", EmployeePositions.Manager, 10000, "an@google.com");
            Employee employee2 = new Employee("Dmitrii", EmployeePositions.Worker, 5000, "dm@google.com");
            Employee employee3 = new Employee("Max", EmployeePositions.Worker, 25000, "bd@google.com");
            Employee employee4 = new Employee("Vova", EmployeePositions.Worker, 45000, "av@google.com");

            employeeRecords.Add(employee);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.Add(employee2);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.Add(employee3);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.Add(employee4);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.Remove(employee2);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.UpdateEmployeeSalary("Andrii", 12000);
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");

            employeeRecords.SearchEmployees("Andrii");
            Console.WriteLine("-------------------------");

            employeeRecords.SortEmployees("Salary");
            PrintEmployees(employeeRecords);
            Console.WriteLine("-------------------------");
            Console.WriteLine("End of Task1.");

            Console.WriteLine("Start of Task2.");
            BookManager bookManager = new BookManager();
            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", "Fiction", 1925, 1);
            Book book2 = new Book("To Kill a Mockingbird", "Harper Lee", "Fiction", 1960, 2);
            Book book3 = new Book("1984", "George Orwell", "Dystopian", 1949, 3);
            bookManager.Add(book1);
            bookManager.Add(book2);
            bookManager.Add(book3);
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.Remove(2);
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.UpdateBook(1, "The Great Gatsby", "F. Scott Fitzgerald", "Classic Fiction", 1925);
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.SearchBooks("1984");
            Console.WriteLine("-------------------------");

            bookManager.AddBookToFront(new Book("Brave New World", "Aldous Huxley", "Dystopian", 1932, 4));
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.AddBookToEnd(new Book("Killers of the Dawn", "Rafik Schami", "Historical Fiction", 1995, 5));
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.AddBookToPosition(new Book("The Catcher in the Rye", "J.D. Salinger", "Fiction", 1951, 6), 2);
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.RemoveBookAtFront();
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.RemoveBookAtEnd();
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            bookManager.RemoveBookAtPosition(2);
            PrintBooks(bookManager);
            Console.WriteLine("-------------------------");

            Console.WriteLine("End of Task2.");
        }
    }
}