using System;
using System.Linq;
using System.Collections.Generic;

Console.WriteLine(" ");
Console.WriteLine(" ");

// Probabilidade conceito: P(E) = (Número de casos favoráveis ao evento) / (Número total de casos possíveis) ou P(E) = (probabilidade de um evento ocorrer) / (pelo espaco amostral)

// Criando uma instancia da classe Probabilidade
Probabilidade probabilidade = new Probabilidade(3, 6);

var probabilidadeEvento3 = probabilidade.CalculateProbabilidade();
Console.WriteLine(probabilidadeEvento3);

// TASK 1: MUDAR VALOR DO EVENTO
// ERRO
// probabilidade.Evento = 2;

// ARRUMAR O ERRO
probabilidade.SetEvento(2);

var probabilidadeEvento2 = probabilidade.CalculateProbabilidade();
Console.WriteLine(probabilidadeEvento2);

// TASK 2: MUDAR O ESPACO AMOSTRAL

// ERRO
// probabilidade.EspacoAmostral = 7;

// USANDO OUTRO ESPACO AMOSTRAL
probabilidade = new Probabilidade(2, 7);

var probabilidadeEvento2EA7 = probabilidade.CalculateProbabilidade();
Console.WriteLine(probabilidadeEvento2EA7);


public class Probabilidade
{
  public decimal Evento { get; private set; }
  public decimal EspacoAmostral { get; private set; }

  public Probabilidade(decimal evento, decimal espacoAmostral)
  {
    Evento = evento;
    EspacoAmostral = espacoAmostral;
  }

  public decimal CalculateProbabilidade()
  {
    var probEvento = Evento / EspacoAmostral;
    return probEvento;
  }

  public void SetEvento(decimal evento)
  {
    Evento = evento;
  }
}   





