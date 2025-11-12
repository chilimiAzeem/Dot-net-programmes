using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal class inherten
    {
        static void Main(string[] args)
        {
            //Branch  branch = new Branch();
            //branch.getbranchdetails();
            //branch.displaybranchdetails();
            //Employee2 emp = new Employee2();
            //emp.getbranchdetails();
            //emp.getemployeedetails();
            //emp.displaybranchdetails();
            // emp.displayemployeedetails();

            salary salary = new salary();
            salary.getbranchdetails();
            salary.getemployeedetails();
            salary.getsalarydetails();
            salary.calculate();

            salary.displaybranchdetails();
            salary.displayemployeedetails();
            salary.displaysalarydetails();
            


        }
    }
    public class Branch
    {
        string branchname;
        int branchid;
        int branchcode;

        public void getbranchdetails()
        {
            Console.WriteLine("enter branch name:");
            branchname = Console.ReadLine();
            Console.WriteLine("enter branch id");
            branchid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter branch code");
            branchcode = Convert.ToInt32(Console.ReadLine());
        }
        public void displaybranchdetails()
        {
            Console.WriteLine("branch name :" + this.branchname);
            Console.WriteLine("branch id :" + this.branchid);
            Console.WriteLine("branch code :" + branchcode);
        }
       
    }
    public class Employee2 : Branch
    {
        string ename;
        int eid;
        string address;
        int age;

        public void getemployeedetails()
        {
            Console.WriteLine("This is employee details with branch details");
            Console.WriteLine("enter employee name:");
            ename = Console.ReadLine();
            Console.WriteLine("enter employee id:");
            eid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter employee address:");
            address = Console.ReadLine();
            Console.WriteLine("enter employee age:");
            age = Convert.ToInt32(Console.ReadLine());
           
        }
        public void displayemployeedetails()
        {
                       Console.WriteLine("employee name :" + ename);
            Console.WriteLine("employee id :" + eid);
            Console.WriteLine("employee address :" + address);
            Console.WriteLine("employee age :" + age);
        }
    }
    public class salary : Employee2
    {
        double basicsalary, hra, da, grosssalary;
        public void getsalarydetails()
        {
            Console.WriteLine("This is salary details with employee and branch details");
            Console.WriteLine("enter basic salary:");
            basicsalary= Convert.ToDouble(Console.ReadLine());
        }
        public void calculate()
        {
           this. hra=basicsalary*0.20;
            this.da=basicsalary*0.10;
            grosssalary = basicsalary + hra + da;
        }
        public void displaysalarydetails()
        {
           // calculate();
            Console.WriteLine("basic salary :" +this. basicsalary);
            Console.WriteLine("hra :" + this.hra);
            Console.WriteLine("da :" + da);
            Console.WriteLine("gross salary :" + grosssalary);
        }










    }
   
    }       














