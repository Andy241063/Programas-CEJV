// Using Classes and Methods

using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");
// Criando uma instancia da classe MyMathGeometrica
MyMathGeometrica mathGeometrica = new MyMathGeometrica();

// Usando os metodos da classe mathGeometrica

// Calculo do perimetro do quadrado
var pQuadrado = mathGeometrica.PQuadrado(5);
Console.WriteLine($"O perímetro do quadrado é {pQuadrado}m");

// Calculo do perimetro do retangulo
var pRetangulo = mathGeometrica.PRetangulo(8, 3);
Console.WriteLine($"O perímetro do retangulo é {pRetangulo}m");

// Calculo do perimetro do triangulo
var pTriangulo = mathGeometrica.PTriangulo(5);
Console.WriteLine($"O perímetro do triangulo é {pTriangulo}m");

// Calculo do perimetro do circulo
var pCirculo = mathGeometrica.PCirculo(20);
Console.WriteLine($"O perímetro do circulo é {pCirculo}m");

// Calculo da area do quadrado
var aQuadrado = mathGeometrica.AQuadrado(6);
Console.WriteLine($"A area do quadrado é {aQuadrado}m²");

// Calculo da area do retangulo
var aRetangulo = mathGeometrica.ARetangulo(8, 2);
Console.WriteLine($"A área do retangulo é {aRetangulo}m²");

// Calculo da área do triangulo
var aTrianguloEquilatero = mathGeometrica.ATriangulo(5, 5);
Console.WriteLine($"A área do triangulo equilatero é {aTrianguloEquilatero}m²");

// Calculo da área do circulo
var aCirculo = mathGeometrica.ACirculo(20);
Console.WriteLine($"A área do circulo é {aCirculo}m²");

// Calculo da área do trapezio
var aTrapezio = mathGeometrica.ATrapezio(10, 5, 2);
Console.WriteLine($"A área do Trapezio é {aTrapezio}m²");

// Calculo do volume do cilindro
var vCilindro = mathGeometrica.VCilindro(5, 10);
Console.WriteLine($"O volume do cilindro é {vCilindro}m³");

// Calculo do volume do cubo
var vCubo = mathGeometrica.VCubo(5, 5, 5);
Console.WriteLine($"O volume do cubo é {vCubo}m³");

// Calculo do volume da esfera
var vEsfera = mathGeometrica.VEsfera(20);
Console.WriteLine($"O volume da esfera é {vEsfera}m³");

  // Criando uma instancia da classe MyMathTrigonometrica
  MyMathTrigonometrica mathTrigonometrica = new MyMathTrigonometrica();

  // Usando os metodos da classe MyMathGeometrica atraves da heranca
  // Calculo da tangente que toca o circulo em um ponto
  var tangenteCirculo = mathTrigonometrica.TangenteCirculo(5, 10);
  Console.WriteLine($"A tangente do circulo tem valor {tangenteCirculo}");

  // Calculo da hipotenusa do triangulo retangulo
  var hipotenusaTRetangulo = mathTrigonometrica.TRetangulo(4, 3);
  Console.WriteLine($"A hipotenusa do triangulo retangulo é {hipotenusaTRetangulo}m");

  var senoCirculo = mathTrigonometrica.Seno(5, 10);
  Console.WriteLine($"O seno do circulo é {senoCirculo}");

  var cossenoCirculo = mathTrigonometrica.Cosseno(5, 10);
  Console.WriteLine($"O cosseno do circulo é {cossenoCirculo}");

public class MyMathGeometrica
{
  // Criando os atributos
  public double BaseTriangulo { get; set; }
  public double AlturaTriangulo { get; set; }
  public double LadoTriangulo { get; set; }
  public double Hipotenusa { get; set; }
  public double CatetoOposto { get; set; }
  public double CatetoAdjacente { get; set; }
  public double BaseQuadrado { get; set; }
  public double AlturaQuadrado { get; set; }
  public double DiagonalQuadrado { get => LadoTriangulo * Math.Sqrt(2); }
  public double BaseRetangulo { get; set; }
  public double AlturaRetangulo { get; set; }
  public double DiagonalRetangulo { get; set; } 
  public double BaseCirculo { get; set; }
  public double Raio { get; set; }
  public double Angulo { get; set; }
  public double Diametro { get; set; }
  public double Perimetro { get; set; }
  public double AlturaCirculo { get; set; }
  public double Corda { get; set; }
  public double Secante { get; set; }
  public double SemiCirculo { get; set; }
  public double LadoLosango { get; set; }
  public double DiagonalMaiorLosango { get; set; }
  public double DiagonalMenorLosango { get; set; }
  public double BaseMaiorTrapezio { get; set; }
  public double BaseMenorTrapezio { get; set; }
  public double alturaTrapezio { get; set; }
  public double Seno { get; set; }
  public double Cosseno { get; set; }
  public double PI { get => 3.14; }
  public double Area { get; set; }
  public double Volume { get; set; }
  public double Diagonal { get; set; }
  public double Base { get; set; }
  public double Largura { get; set; }
  public double Altura { get; set; }
  public double Lado { get; set; }
  public double Profundidade { get; set; }
  public double Quadrado { get; set; }
  public double Retangulo { get; set; }
  public double Triangulo { get; set; }
  public double Losango { get; set; }
  public double Trapezio { get; set; }
  public double Circulo { get; set; }
  public double Esfera { get; set; }
  public double Cubo { get; set; }
  public double Paralelepipedo { get; set; }
  public double Cilindro { get; set; }

  // Criando Metodos de Geometria
  public double PQuadrado(double ladoQuadrado)
  {
    return ladoQuadrado * 4;
  }

  public double PRetangulo(double baseRetangulo, double alturaRetangulo)
  {
    return (baseRetangulo * 2) + (alturaRetangulo * 2);  
  }

  public double PTriangulo(double ladoTriangulo)
  {
    return ladoTriangulo * 3;
  }

  public double PCirculo(double raio)
  {
    return (2 * PI) * raio;
  }

  public double AQuadrado(double baseQuadrado)
  {
    return baseQuadrado * 4;
  }

  public double ARetangulo(double baseRetangulo, double alturaRetangulo)
  {
    return baseRetangulo * alturaRetangulo;  
  }

  public double ATriangulo(double baseTriangulo, double alturaTriangulo)
  {
    return (baseTriangulo * alturaTriangulo) / 2;
  }

  public double ACirculo(double raio)
  {
    return PI * (raio *= raio);
  }

  public double ATrapezio(double baseMaiorTrapezio, double baseMenorTrapezio, double altura)
  {
    return ((baseMaiorTrapezio + baseMenorTrapezio) * altura) / 2;  
  }

  public double VCilindro(double raio, double altura)
  {
    return (PI * (raio *= raio)) * altura;  
  }

  public double VCubo(double comprimento, double altura, double profundidade)
  {
    return (comprimento * altura * profundidade);  
  }

  public double VEsfera(double raio)
  {
    return (4/3) * PI * Math.Pow(raio, 3);
  }

  // Criando Metodos de Trigonometria
  // Calculando a tangente que toca em um dos vertices do triangulo retangulo inscrito no circulo
  public double TangenteCirculo(double seno, double cosseno)
  {
    return seno / cosseno;
  }

  // Calculando a hipotenusa do triangulo retangulo
  public double TRetangulo(double catetoOposto, double catetoAdjacente)
  {
    var hipotenusa = Math.Sqrt((catetoOposto *= catetoOposto) + (catetoAdjacente *= catetoAdjacente));
    return hipotenusa;
  }
}

// Criando a classe MyMathTrigonometrica que herda da classe MyMathGeometrica
public class MyMathTrigonometrica : MyMathGeometrica
{
  // Criando Metodos da Trigonometria

  // Calculando o seno do triangulo retangulo inscrito no circulo
  public new double Seno(double catetoOposto, double hipotenusa)
  {
    return catetoOposto / hipotenusa;
  }

  // Calculando o cosseno do triangulo retangulo inscrito no circulo
  public new double Cosseno(double catetoAdjacente, double hipotenusa)
  {
    return catetoAdjacente / hipotenusa;    
  }
}
