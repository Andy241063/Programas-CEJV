using System;
using System.Collections.Generic;
using System.Linq;

// Practicing Lists and methods

// I AM HAPPY BECAUSE I RUN THE PROGRAM ONCE AND IT WORKED !!!!!!

var raqueteList = new List<Raquete>()
{
    new Raquete() { Marca = "Wilson", Modelo = "Blade", Peso = 300, Tamanho = 270, Material = "Carbono" },
    new Raquete() { Marca = "Babolat", Modelo = "Pure Aero", Peso = 300, Tamanho = 270, Material = "Carbono" },
    new Raquete() { Marca = "Head", Modelo = "Graphene 360+", Peso = 300, Tamanho = 270, Material = "Carbono" },
    new Raquete() { Marca = "Yonex", Modelo = "VCORE", Peso = 300, Tamanho = 270, Material = "Carbono" },
};

var bolaList = new List<Bola>()
{
    new Bola() { Marca = "Wilson", Modelo = "US Open", Peso = 58.5, Tamanho = 65, Material = "Couro" },
    new Bola() { Marca = "Babolat", Modelo = "Pure Drive", Peso = 58.5, Tamanho = 65, Material = "Couro" },
    new Bola() { Marca = "Head", Modelo = "Graphene", Peso = 58.5, Tamanho = 65, Material = "Couro" },
    new Bola() { Marca = "Dunlop", Modelo = "Green Speed", Peso = 58.5, Tamanho = 65, Material = "Couro" },
};

var quadraList = new List<Quadra>()
{
    new Quadra() { Tipo = "Saibro", Tamanho = 23.77, Piso = "Saibro" },
    new Quadra() { Tipo = "Grama", Tamanho = 23.77, Piso = "Grama" },
    new Quadra() { Tipo = "Quadra Rapida", Tamanho = 23.77, Piso = "Cimento" },
};

var tenisList = new List<Tenis>()
{
    new Tenis() { Marca = "Adidas", Modelo = "CourtJam", Peso = 200, Tamanho = 41, Material = "Couro" },
    new Tenis() { Marca = "Nike", Modelo = "Court", Peso = 200, Tamanho = 41, Material = "Couro" },
    new Tenis() { Marca = "Asics", Modelo = "GT-2000", Peso = 200, Tamanho = 41, Material = "Couro" },
};

var utilidadesTenis = new UtilidadesTenis();

for (int i=0; i < quadraList.Count; i++)
{
    if (quadraList[i].Tipo == "Saibro")
    {
        utilidadesTenis.EscolherTenis(tenisList[i].Modelo, tenisList[i].Peso, tenisList[i].Material);
    }
}

for (int i=0; i < raqueteList.Count; i++)
{
    if (raqueteList[i].Marca == "Yonex")
    {
        utilidadesTenis.EscolheRaquete(raqueteList[i].Marca);
    }
}

for (int i=0; i < bolaList.Count; i++)
{
    if (bolaList[i].Marca == "Yonex")
    {
        utilidadesTenis.EscolherBola(bolaList[i].Marca);
    }
}

public class UtilidadesTenis
{
    public void EscolherTenis(string modelo, double peso, string material)
    {
        Console.WriteLine($"O tenis do modelo {modelo} é próprio para o saibro, com peso {peso} e material {material}");
    }

    public void EscolheRaquete(string marca)
    {
        Console.WriteLine($"\nA raquete {marca} é uma das melhores");
    }

    public void EscolherBola(string marca)
    {
        Console.WriteLine($"A {marca} é a melhor bola, considerando custo e benefício");
    }
}

public class Raquete
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public double Peso { get; set; }
    public double Tamanho { get; set; }
    public string Material { get; set; }
}

public class Bola
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public double Peso { get; set; }
    public double Tamanho { get; set; }
    public string Material { get; set; }
}

public class Quadra
{
    public string Tipo { get; set; }
    public double Tamanho { get; set; }
    public string Piso { get; set; }
}

public class Tenis
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public double Peso { get; set; }
    public double Tamanho { get; set; }
    public string Material { get; set; }
}