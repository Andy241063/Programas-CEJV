using System;
using System.Linq;
using System.Collections.Generic;

Console.WriteLine("");
Console.WriteLine("");

// Algoritmo O(n): trabalhar com lista de funcionario e dicionario de pessoas para descobrir cpf dos funcionarios, usando ToDictionary e TryGetValue
var joao = new Pessoa() { cpf = 123, nome = joao };
var pessoaList = new List<Pessoa>() {
  joao,
  new Pessoa() { cpf = 321, nome = "Maria" },
  new Pessoa() { cpf = 432, nome = "Augusto" },
  new Pessoa() { cpf = 543, nome = "Andre" },
  new Pessoa() { cpf = 654, nome = "Jose" },
  new Pessoa() { cpf = 756, nome = "Clelia" },
  new Pessoa() { cpf = 876, nome = "Gabriel" }
};

var funcionarioList = new List<Funcionario>() {
  new Funcionario() { matricula = 1, nome = "Joao" },
  new Funcionario() { matricula = 2, nome = "Maria" },
  new Funcionario() { matricula = 3, nome = "Augusto" },
  new Funcionario() { matricula = 4, nome = "Andre" },
  new Funcionario() { matricula = 5, nome = "Jose" },
  new Funcionario() { matricula = 6, nome = "Clelia" },
  new Funcionario() { matricula = 7, nome = "Gabriel" },
  new Funcionario() { matricula = 8, nome = "Alberto" }
};

// Algoritmo O(n): trabalhar com lista de funcionario e dicionario de pessoas para descobrir cpf dos funcionarios 
// Dica O(n): usar o método ToDictionary (com a KEY: nome E valor: CPF)

var pessoaDictionary = pessoaList.ToDictionary(p => p.nome, p => p.cpf);

foreach (var funcionario in funcionarioList)
{
  try
  {
    var cpf = pessoaDictionary[funcionario.nome];

    if(funcionario.nome == "Clelia")
    {
      throw new Exception();
    }

    Console.WriteLine($"O {funcionario.nome} de matrícula {funcionario.matricula} tem cpf {pessoaDictionary[funcionario.nome]}");
  }
  catch (KeyNotFoundException e)
  {
    Console.WriteLine($"something went wrong, some employee was not found!");
    Console.WriteLine(e.Message);
  }
  catch(Exception e)
  {
    Console.WriteLine($"Aconteceu um erro inesperado! Erro: {e.Message}");
  }
}

foreach (var funcionario in funcionarioList)
{
  if (pessoaDictionary.TryGetValue(funcionario.nome, out var cpf))
  {
  Console.WriteLine($"O {funcionario.nome} de matrícula {funcionario.matricula} tem cpf {pessoaDictionary[funcionario.nome]}");
  }
  else
  {
  Console.WriteLine($"O {funcionario.nome} nao tem cpf no dicionario de pessoa !");
  }
}

public class Pessoa
{
  public int cpf { get; set; }
  public string nome { get; set; }
}

public class Funcionario
{
  public int matricula { get; set; }
  public string nome { get; set; }
}