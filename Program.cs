using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.display();
        }
    }
    //default constructor
    public class Employee
    {
        String ename;
        int eid;
        float esalary;
         
        public Employee()
        {
            this.ename= "John Doe";
            this.eid = 101;
           this. esalary = 50000.0f;
        }
        public void display()
        {
            Console.WriteLine("Employee Name: " + ename);
            Console.WriteLine("Employee ID: " + eid);
            Console.WriteLine("Employee Salary: " + esalary);
        }


    }
    
        
    }





