using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal class overriding2
    {
        static void Main(string[] args)
        {
            manager manager = new manager();
            manager.getemployeedetails();
            manager.displayemployeedetails();
        }
    }

    public class employee
    {
        protected int empid;
        protected string empname;
        string empaddress;
        int empage;

        public  virtual void getemployeedetails()
        {
            Console.WriteLine("enter employee details:");
            Console.WriteLine("enter employee id:");
            this.empid=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter employee name:");
            this.empname=Console.ReadLine();
            Console.WriteLine("enter employee address:");
            this.empaddress=Console.ReadLine();
            Console.WriteLine("enter employee age:");
            this.empage=Convert.ToInt32(Console.ReadLine());

        }
        public virtual void displayemployeedetails()
        {
           Console.WriteLine("these are employee details:");
            Console.WriteLine("empid is :" + this.empid);
            Console.WriteLine("empname is :" + this.empname);
            Console.WriteLine("empaddress is :" + this.empaddress); 
            Console.WriteLine("empage is :" + this.empage);
        }

    }
       public class manager : employee
    {
        double ca;
        double bonus;

        public override void getemployeedetails()
        {
            Console.WriteLine("enter employee details:");
            Console.WriteLine("enter employee id:");
            this.empid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter employee name:");
            this.empname = Console.ReadLine();
            Console.WriteLine("enter ca:"); 
            this.ca=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("enter bonus:");
            this.bonus=Convert.ToDouble(Console.ReadLine());


        }
        public override void displayemployeedetails()
        {
            Console.WriteLine("these are manager details:");
            Console.WriteLine("empid is :" + this.empid);
            Console.WriteLine("empname is :" + this.empname);
            Console.WriteLine("ca is :" + this.ca);
            Console.WriteLine("bonus is :" + this.bonus);

        }
    }
















}
