using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dot_net_programmes
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            employee1 e = new employee1(101, "John Doe", "123 Main St", 50000.0);
            //e.display();
            // Console.WriteLine("Employee No using property: " + e.eno);
            //e.eno= 102; // This line will cause a compile-time error
            //Console.WriteLine(" modified Employee No using property: " + e.eno);

            Console.WriteLine("Employee No using indexer: " + e[0]);
            Console.WriteLine("Employee Name using indexer: " + e[1]);
            Console.WriteLine("Employee addrss using indexer: " + e[2]);
            Console.WriteLine("Employee salary using indexer: " + e[3]);

            // e.eno= 102; // This line will cause a compile-time error if try to set value
            Console.WriteLine(" modified Employee No using indexer: " + e[0]);
            e[0] = 102; // Setting value using indexer
            Console.WriteLine(" modified Employee No using indexer: " + e[0]);

            Console.WriteLine("Employee No using indexer: " + e["eno"]);
            Console.WriteLine("Employee Name using indexer: " + e["ename"]);
            Console.WriteLine("Employee addrss using indexer: " + e["address"]);
            Console.WriteLine("Employee salary using indexer: " + e["salary"]);
            Console.WriteLine(" modified Employee No using indexer: " + e["eno"]);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Press any key to exit...");



        }
    }

    public class employee1
    {

        int eno;
        string ename, address;
        double salary;

        public employee1(int eno, string ename, string address, double salary)
        {
            this.eno = eno;
            this.ename = ename;
            this.address = address;
            this.salary = salary;
        }

        public object this[int index]
        {
            get
            {
                if (index == 0)
                    return eno;
                else if (index == 1)
                    return ename;
                else if (index == 2)
                    return address;
                else if (index == 3)
                    return salary;
                else
                    return null;
            }
            set
            {
                if (index == 0)
                    eno = (int)value;
                else if (index == 1)
                    ename = (string)value;
                else if (index == 2)
                    address = (string)value;
                else if (index == 3)
                    salary = (double)value;
            }




        }
        public object this[string name]
        {
            get
            {
                if (name == "eno")
                {
                    return eno;

                }
                else if (name == "ename")
                {
                    return ename;
                }
                else if (name == "address")
                {
                    return address;
                }
                else if (name == "salary")
                {
                    return salary;
                }
                else
                {
                    return null;
                }
            }


        }



    }
}

