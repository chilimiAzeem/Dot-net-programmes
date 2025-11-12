using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    internal class Overloading
    {
        static void Main(string[] args)
        {
            sample s = new sample();
            Console.WriteLine("Addition of two integers: " + s.add(10, 20));
            Console.WriteLine("Addition of three integers: " + s.add(10, 20, 30));
            Console.WriteLine("Addition of two floats: " + s.add(10.5f, 20.5f));
            Console.WriteLine("Addition of three floats: " + s.add(10.5f, 20.5f, 30.5f));
            Console.WriteLine("Addition of two doubles: " + s.add(10.5, 20.5));
           Console.WriteLine("Concatenation of two strings: " + s.add("Hello, ", "World!"));
            Console.ReadLine();       
        }
       
    }



    public class sample
    {
        public int add(int a, int b)
        {
            return a + b;
        }
        public int add(int a, int b, int c)
        {
            return a + b + c;
        }
        public float add(float a, float b)
        {
            return a + b;
        }
        public float add(float a, float b, float c)
        {
            return a + b + c;
        }
        public double add(double a, double b)
        {
            return a + b;
        }
        public string add(string a, string b)
        {
            return a + b;
        }
    }
}