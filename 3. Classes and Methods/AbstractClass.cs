using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");

// Practicing abstract classes and methods
Veiculo carro = new Carro();

carro.Frear();
carro.Acelerar();

public abstract class Veiculo
{
  public abstract void Frear();
  public abstract void Acelerar();
}

public class Carro : Veiculo
{
  public override void Frear()
  {
    Console.WriteLine("O carro está freiando");
  }

  public override void Acelerar()
  {
    Console.WriteLine("O carro está acelerando");
  }
}


