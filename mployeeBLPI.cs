using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample
{
    //This is the Class that is going to consume the services provided by the IEmployeeDAL Class
    //That means it is the Dependent Class which Depending on the IEmployeeDAL Class
    public class EmployeeBLPI
    {
        public IEmployeeDALPI employeeDALPI;
        //Injecting the Dependency Object using Public Property
        public IEmployeeDALPI EmployeeDataObject
        {
            set
            {
                this.employeeDALPI = value;
            }
        }
        public List<Employee> GetAllEmployees()
        {
            return employeeDALPI.SelectAllEmployees();
        }
    }
}
