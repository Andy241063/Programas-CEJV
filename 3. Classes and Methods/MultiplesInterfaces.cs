using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");

// Multiples Interfaces

interface IVehicle
{
  void Accelerate();
}

interface ICar
{
  void Brake();
}

class Moto : Car, IVehicle
{
  void Accelerate()
  {
    Console.WriteLine("A moto está acelerando muito rapido");
  }
  void Brake()
  {
    Console.WriteLine("Essa moto frea bem !");
  }
}

Vehicle vehicle = new Vehicle();
Vehicle car = new Car();
Vehicle Moto = new Moto();

car.accelerate();
moto.Brake();