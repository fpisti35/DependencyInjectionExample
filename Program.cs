using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Constructor Injection Example
            //Create an Instance of EmployeeBL and Inject the Dependency Object as an Argument to the Constructor
            Console.WriteLine("Constructor Injection Example");
            EmployeeBLCI employeeBL = new EmployeeBLCI(new EmployeeDALCI());
            List<Employee> ListEmployeeCI = employeeBL.GetAllEmployees();
            foreach (Employee emp in ListEmployeeCI)
            {
                Console.WriteLine($"ID = {emp.ID}, Name = {emp.Name}, Department = {emp.Department}");
            }

            Console.WriteLine("---------------------------------------------------");

            //Property Injection Example
            //Create an Instance of Client Class i.e. EmployeeBL 
            Console.WriteLine("Property Injection Example");
            EmployeeBLPI employeeBLPI = new EmployeeBLPI();
            //Inject the Dependency Object using the Public Property of the Client Class
            employeeBLPI.EmployeeDataObject = new EmployeeDALPI();
            List<Employee> ListEmployeePI = employeeBLPI.GetAllEmployees();
            foreach (Employee emp in ListEmployeePI)
            {
                Console.WriteLine($"ID = {emp.ID}, Name = {emp.Name}, Department = {emp.Department}");
            }

            Console.WriteLine("---------------------------------------------------");

            //Method Injection Example
            //Create an Instance of Client Class i.e. EmployeeBL
            Console.WriteLine("Method Injection Example");
            EmployeeBLMI employeeBLMI = new EmployeeBLMI();
            //Inject the Dependency Object as an Argument of the GetAllEmployees Method
            List<Employee> ListEmployeeMI = employeeBLMI.GetAllEmployees(new EmployeeDALPI());
            foreach (Employee emp in ListEmployeeMI)
            {
                Console.WriteLine($"ID = {emp.ID}, Name = {emp.Name}, Department = {emp.Department}");
            }
            Console.ReadKey();            
        }
    }
}
