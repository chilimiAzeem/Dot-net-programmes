using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dot_net_programmes
{
    public class overriding
    {
        static void Main(string[] args)
        {
            cargoplane  cp= new cargoplane();
            passengerplane pp= new passengerplane();
            //cp.takeoff();
            //cp.fly();
            //cp.land();

            //pp.takeoff();
            //pp.fly();
            //pp.land();

            Airport airport = new Airport();    
            airport.permit(cp);
            airport.permit(pp);
            airport.permit(cp);



        }
    }


    public class plane1
    {
        public void takeoff()
        {
            Console.WriteLine("Plane is taking off");
        }
        public void fly()
        {
            Console.WriteLine("Plane is flying");
        }
        public void land()
        {
            Console.WriteLine("Plane is landing");
        }
    }

    public class cargoplane : plane1
    {
               public void takeoff()
        {
            Console.WriteLine("Cargo plane is flying at lower altitude");
        }
        public void fly()
        {
            {
                Console.WriteLine("Cargo plane is carrying cargo");
            }
        }
        public void land()
        {
            Console.WriteLine("Cargo plane is landing with heavy cargo");
        }
    }
    public class passengerplane : plane1
    {
        public void takeoff()
        {
            Console.WriteLine("Passenger plane is flying at higher altitude");
        }
        public void fly()
        {
            Console.WriteLine("Passenger plane is carrying passengers");
        }
        public void land()
        {
            Console.WriteLine("Passenger plane is landing with passengers");
        }
    }
    public class Airport
    {
      public void permit(plane1 p)
        {
            p.takeoff();
            p.fly();
            p.land();
        }
    }


}   















