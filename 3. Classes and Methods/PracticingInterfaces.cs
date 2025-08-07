using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");

// Practicing Interfaces

Car car = new Car();
Moto moto = new Moto();

var vehicleList = new List<IVehicle>()
{
  car, moto
};

foreach(var vehicle in vehicleList)
{
  vehicle.Run();
}

// Car implements IVehicle
class Car : IVehicle
{ 
  public void Run()
  {
    Console.WriteLine("The car runs");
  }

  public void Brake()
  {
    Console.WriteLine("The car brakes");
  }

  public void Accelerate()
  {
    Console.WriteLine("The car accelerates");
  }

  public void Stop()
  {
    Console.WriteLine("The car stops");
  }
}

// Moto implements IVeiculo
class Moto : IVehicle
{
  public void Run()
  {
    Console.WriteLine("The moto runs");
  }

  public void Brake()
  {
    Console.WriteLine("The moto brakes");
  }

  public void Accelerate()
  {
    Console.WriteLine("The moto accelerates");
  }

  public void Stop()
  {
    Console.WriteLine("The moto stops");
  }
}

// single interface
interface IVehicle
{
  void Run();
  void Brake();
  void Accelerate();
  void Stop();
}