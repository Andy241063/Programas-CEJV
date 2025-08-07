using System;
using System.Collections.Generic;
using System.Linq;

// Practicing classes and methods
Console.WriteLine("");

var carroList = new List<Carro>()
{
  new Carro() { Marca = "Ford", Modelo = "Mustang", Cor = "Branca", AnoFabricacao = 1969, Potencia = 2.0 },
  new Carro() { Marca = "Chevrolet", Modelo = "Camaro", Cor = "Amarela", AnoFabricacao = 1969, Potencia = 2.5 },
  new Carro() { Marca = "Dodge", Modelo = "Challenger", Cor = "Grenar", AnoFabricacao = 1969, Potencia = 2.5 },
  new Carro() { Marca = "Pontiac", Modelo = "GTO", Cor = "Preta", AnoFabricacao = 1969, Potencia = 1.8 },
  new Carro() { Marca = "Plymouth", Modelo = "Barracuda", Cor = "Azul", AnoFabricacao = 1969, Potencia = 2.6 },
  new Carro() { Marca = "AMC", Modelo = "Javelin", Cor = "Verde", AnoFabricacao = 1969, Potencia = 2.3 },
  new Carro() { Marca = "Fiat", Modelo = "Palio Weekend", Cor = "Verde", AnoFabricacao = 2009, Potencia = 1.0}
};

Console.WriteLine("\nLista Original");
foreach (var carro in carroList)
{
  Console.WriteLine($"O carro {carro.Modelo} da marca {carro.Marca} fabricado no ano {carro.AnoFabricacao} tem cor {carro.Cor} e potencia {carro.Potencia}");
}

for (int i=0; i < carroList.Count; i++)
{
  if (carroList[i].Potencia > 2.0)
  {
      carroList[i].Potencia = 2.0;
  }

  if (carroList[i].Cor == "Verde")
  {
      carroList[i].Cor = "Vermelha";
  }

  if (carroList[i].Marca == "Ford")
  {
      carroList[i].Marca = "Fiat";
      carroList[i].Modelo = "Siena Fire";
      carroList[i].AnoFabricacao = 2003;
  }
}

Console.WriteLine("");
Console.WriteLine("");

Console.WriteLine("\nLista Modificada");
foreach (var carro in carroList)
{
  Console.WriteLine($"O carro {carro.Marca} de modelo {carro.Modelo} fabricado no ano {carro.AnoFabricacao} tem cor {carro.Cor} e potencia {carro.Potencia}");
}

public class Carro
{
  public string Marca { get; set; }
  public string Modelo {get; set; }
  public string Cor { get; set; }
  public int AnoFabricacao { get; set; }
  public double Potencia {get; set; }
}