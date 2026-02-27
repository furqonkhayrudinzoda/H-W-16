using System;
namespace HW_16;
public class Car:IVehicle
{
 public int Refuell {get;set;}
    public Car(int refuel)
    {
        Refuell = refuel;
    }
    public void Drive()
    {
        if(Refuell > 0)
        {
            Console.WriteLine("Driving");
        }
        else
        {
            Console.WriteLine("You need to refuel");
        }
    }
    public bool Refuel(int refuel)
    {
        Refuell += refuel;
        return true;
    }
}
