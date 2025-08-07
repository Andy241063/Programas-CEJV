using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");

// Practicing polimorphism

  Veiculo veiculo = new Veiculo();
  Veiculo carro = new Carro();
  Veiculo moto = new Moto();

  veiculo.Correr();
  carro.Correr();
  moto.Correr();

// Usando polimorfismo para sobrescrever o metodo da classe pai
// Usando 'virtual' e 'override' para sobrescrever o metodo da classe pai'
class Veiculo
{
  public virtual void Correr()
  {
    Console.WriteLine("Os veiculos correm !");
  }
}

class Carro : Veiculo
{
  public override void Correr()
  {
    Console.WriteLine("O carro corre !");
  }
}

class Moto : Veiculo
{
  public override void Correr()
  {
    Console.WriteLine("A moto corre !");
  }
}
