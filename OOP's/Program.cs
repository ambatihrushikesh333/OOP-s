using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_s
{
        class Employees
        {
            int empid;
            string empname;
            int empsalary;
            static string companyname = "Microsoft";

            public void GetEmployeeDetails()
            {
                Console.WriteLine("Enter employee id");
                empid = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter employee name");
                empname = Console.ReadLine();
                Console.WriteLine("Enter employee salary");
                empsalary = Convert.ToInt32(Console.ReadLine());
            }
            public void DisplayEmployeeDetails()
            {
                Console.WriteLine("Employee id {0}", empid);
                Console.WriteLine("Employee name {0}", empname);
                Console.WriteLine("Employee salary {0}", empsalary);
                Console.WriteLine("Company name {0}", companyname);
            }
        }
        internal class Employee
        {
            static void Main(string[] args)
            {
                Employees[] emp = new Employees[5];
                for (int i = 0; i < 5; i++)
                {
                    emp[i] = new Employees();
                    emp[i].GetEmployeeDetails();
                }
                for (int j = 0; j < 5; j++)
                {
                    emp[j].DisplayEmployeeDetails();
                }
            }
        }

}
