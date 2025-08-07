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
      // Usando 'new' para nao sobrescrever o metodo da classe pai'
      class Veiculo
      {
        public void Correr()
        {
          Console.WriteLine("Os veiculos correm");
        }
      }

      class Carro : Veiculo
      {
        public new void Correr()
        {
          Console.WriteLine("O carro está correndo");
        }
      }

      class Moto : Veiculo
      {
        public new void Correr()
        {
          Console.WriteLine("O moto está correndo");
        }
      }