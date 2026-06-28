
using System;

namespace AbstractClassAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a new Employee object and set its properties.
            Employee employee = new Employee()
            {
                firstName = "Sample",
                lastName = "Student"
            };

            // Call the SayName() method implemented in Employee.
            employee.SayName();

            // End of program
            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
