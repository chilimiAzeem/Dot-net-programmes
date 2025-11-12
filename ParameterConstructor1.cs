using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal class ParameterConstructor1
    {
        static void Main(string[] args)
        {
            Employee1 employee = new Employee1();
            employee.display();
           /* Employee1 es = new Employee1("Bob Johnson", 103, 70000.0f);
            es.display()*/;

        }
    }
    public class Employee1
    {
        String ename;
        int eid;
        float esalary;


        public Employee1()
        {

        }
         public Employee1( String ename, int eid,  float esalary)
         {
          this.ename = ename;
             this.eid = eid;
             this.esalary = esalary;
         }
        public void display()
        {
            Console.WriteLine("employee name :" + ename);
            Console.WriteLine("employee id: " + eid);
            Console.WriteLine("employee salary: " + esalary);

        }







    }
}


