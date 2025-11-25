using System;

namespace ConsoleApp3
{
    public class Employee
    {
        public int EmpId;
        public string Name;
        private decimal Salary;
        internal string Department;

    public Employee(int empid, string name, decimal salary, string dept)
        {
            EmpId = empid;
            Name = name;
            Salary = salary;
            Department= dept;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating object of the class Employee
            //Employee E = new Employee(1, "Deepak", 0, "Sales");
            //Console.WriteLine("Emp Id: {0}", E.EmpId);
            //Console.WriteLine("Name: {0}", E.Name);
            ////Console.WriteLine("Salary: {0}", E.Salary);
            //Console.WriteLine("Department : {0}", E.Department);
            int a = 10;
            int b = 7;

            b = a;
            Console.WriteLine(" a = {0}, b = {1}", a, b);
            a = 15;
            Console.WriteLine(" a = {0}, b = {1}", a, b);

            Console.ReadLine();
        }
    }
}
