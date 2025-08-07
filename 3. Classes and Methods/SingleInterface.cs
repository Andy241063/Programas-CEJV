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
    Console.WriteLine("O carro corre");
  }

  public void Brake()
  {
    Console.WriteLine("O carro freia");
  }

  public void Accelerate()
  {
    Console.WriteLine("O carro acelera");
  }

  public void Stop()
  {
    Console.WriteLine("O carro para");
  }
}

// Moto implements IVeiculo
class Moto : IVehicle
{
  public void Run()
  {
    Console.WriteLine("O moto corre");
  }

  public void Brake()
  {
    Console.WriteLine("O moto frea");
  }

  public void Accelerate()
  {
    Console.WriteLine("O moto acelera");
  }

  public void Stop()
  {
    Console.WriteLine("O moto para");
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