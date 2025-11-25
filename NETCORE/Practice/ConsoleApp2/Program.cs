using System;
using ConsoleApp3;


namespace ConsoleApp2
{
  
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating object of the class Employee
            Employee E = new Employee(1, "Deepak", 0, "Sales");
            Console.WriteLine("Emp Id: {0}", E.EmpId);
            Console.WriteLine("Name: {0}", E.Name);
            //Console.WriteLine("Salary: {0}", E.Salary);
            Console.WriteLine("Department : {0}", E.Department);
            Console.ReadLine();
        }
    }
}
