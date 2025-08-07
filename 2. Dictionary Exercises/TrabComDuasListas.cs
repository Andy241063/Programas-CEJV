using System;
using System.Linq;
using System.Collections.Generic;

Console.WriteLine("");
Console.WriteLine("");
  
// Algoritmo O(n^2): trabalhar com as 2 listas para descobrir o cpf dos funcionarios
var joao = new Pessoa() { cpf = 123, nome = "Joao" };
var maria = new Pessoa() { cpf = 321, nome = "Maria" };
  
var pessoaList = new List<Pessoa>() {
  joao, maria,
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
  new Funcionario() { matricula = 7, nome = "Gabriel" }
};

// Comparacao de indice por indice de duas listas
for(int i = 0; i < Math.Min(pessoaList.Count, funcionarioList.Count); i++) // O(n) tirar duvida desta linha
{
  if(pessoaList[i].nome == funcionarioList[i].nome)
  {
    Console.WriteLine($"O {funcionarioList[i].nome} de matrícula {funcionarioList[i].matricula} tem cpf {pessoaList[i].cpf}");
  }
}

// output: para cada funcionário escrever "O {FULANO} de matrícula {X} tem cpf {Y}"

// Algoritmo O(n^2): trabalhar com as 2 listas para descobrir o cpf dos funcionarios

foreach (Pessoa pessoa in pessoaList)
{
  foreach (Funcionario funcionario in funcionarioList)
  {
    if (pessoa.nome == funcionario.nome)
    {

      Console.WriteLine($"O {funcionario.nome} de matrícula {funcionario.matricula} tem cpf {pessoa.cpf}");

    }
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

