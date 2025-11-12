using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal interface Interface1
    {
        void Getempdata();
        void Displayempdata();
    }
    public class empdetails : Interface1
    {
        int empid;
        string empname;
        int empsalary;
        public void Getempdata()
        {
            Console.WriteLine("Enter employee id:");
            empid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter employee name:");
            empname = Console.ReadLine();
            Console.WriteLine("Enter employee salary:");
            empsalary = Convert.ToInt32(Console.ReadLine());
        }
        public void Displayempdata()
        {
            Console.WriteLine("Employee id: " + empid);
            Console.WriteLine("Employee name: " + empname);
            Console.WriteLine("Employee salary: " + empsalary);
        }
    }

    public class main {

        static void Main(string[] args)
        {
                empdetails empdetails = new empdetails();   
            empdetails.Getempdata();
            empdetails.Displayempdata();
            Console.ReadLine();
        }

    }
    
    
}
