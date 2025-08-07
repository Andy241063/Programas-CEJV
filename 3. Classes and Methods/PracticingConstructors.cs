using System;
using System.Linq;
using System.Collections.Generic;

//var joao = new Pessoa() { Cpf = 123, NomeCompleto = "Joao" };
//var joaoComConstrutor = new Pessoa(123, "Joao");
//var circulo = new Circulo() { Raio = 1M, Area = 3.14M }; // ERRO

var circulo = new Circulo(1M); // M = decimal
var area = circulo.Area;
var raio = circulo.Raio;
Console.WriteLine($"Com raio {raio} a area é {area}");
Console.WriteLine(circulo.SetRaio(2M));


public class Circulo
{
  public decimal Raio { get; private set; }
  public decimal Area { get; private set; }
  private decimal PI = 3.14M;

  public Circulo(decimal raio) // Constructor
  {
    SetRaio(raio);
  }

  // Esse metodo recalcula a area quando o raio é mudado
  public string SetRaio(decimal raio) 
  {
    Raio = raio;
    Area = CalculateArea(raio);

    return $"O raio foi mudado para {raio} e área para {Area}";
  }

  private decimal CalculateArea(decimal raio)
  {
    var area = PI * (raio * raio);
    return area;
  }
}

/*public class Pessoa
{
  public int Cpf { get; set; }
  public string NomeCompleto { get; set; }

  public Pessoa(int cpf, string nome, string sobrenome)
  {
    Cpf = cpf;
    NomeCompleto = nome + " " + sobrenome;
  }
}

var joao = new Pessoa() { Cpf = 123, NomeCompleto = "Joao" };

var joaoComConstrutor = new Pessoa(123, "Joao");

public class Pessoa
{
  public int Cpf { get; set; }
  public string NomeCompleto { get; set; }

  public Pessoa(int cpf, string nome, string sobrenome)
  {
    Cpf = cpf;
    NomeCompleto = nome + " " + sobrenome;
  }
}

//var circulo = new Circulo() { Raio = 1M, Area = 3.14M }; // ERRO


var circulo = new Circulo(1M);

circulo.SetRaio(2M);

var area = circulo.Area;

public class Circulo
{
  public decimal Raio { get; }
  public string Area { get; }
  private decimal PI = 3.14M;

  public Circulo(decimal raio)
  {
    SetRaio(raio);
  }

  public void SetRaio(decimal raio){
    Raio = raio;
    Area = CalculateArea(raio);
  }

  private decimal CalculateArea(decimal raio)
  {
    var area = PI * raio * raio;
    Console.WriteLine(area);
    return area;
  }
}*/
