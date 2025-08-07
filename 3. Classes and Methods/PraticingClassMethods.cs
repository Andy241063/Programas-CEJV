// Using Classes and Methods
using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("");
Console.WriteLine("");

int cpf = Convert.ToInt32(Console.ReadLine());
string nomePessoa = Console.ReadLine();
string enderecoPessoa = Console.ReadLine();
string telefonePessoa = Console.ReadLine();

// Criando uma instancia da classe pessoa
Pessoa pessoa = new Pessoa(cpf, nomePessoa, enderecoPessoa, telefonePessoa);

// Pessoa pessoa2 = new Pessoa() { Cpf = cpf, Nome = nomePessoa, Endereco = enderecoPessoa, Telefone = telefonePessoa };

if (!pessoa.CriticaDados())
{
    Console.WriteLine("Os dados estão corretos:");
    Console.WriteLine($"O cpf da {pessoa.Nome} é {pessoa.Cpf}, seu endereço é {pessoa.Endereco} e seu telefone é {pessoa.Telefone}");
}

// Criando a classe pessoa
public class Pessoa
{
    // Criando os atributos
    public int? Cpf { get; set; }
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Telefone { get; set; }

    public Pessoa()
    {

    }

    // Criando o construtor
    public Pessoa(int cpf, string nome, string endereco, string telefone)
    {
        Cpf = cpf;
        Nome = nome;
        Endereco = endereco;
        Telefone = telefone;
    }

    // Criando o método para validar os dados
    public bool CriticaDados()
    {
        var critica = Cpf == null || Nome == null || Endereco == null || Telefone == null;
        if (critica)
        {
            Console.WriteLine("Campo não pode ser nulo");
        }
        return critica;
    }
}


//public class Pessoa
//{
//    // Criando os atributos
//    public int? cpf { get; set; }
//    public string nome { get; set; }
//    private string nomeCompleto;
//    public int idade { get => Convert.ToInt32((DateTime.Now - nascimento))/365; }
//    public DateTime nascimento;
//    public string endereco { get; set; }
//    public string telefone { get; set; }

//    // Criando o construtor
//    public Pessoa(int cpfPessoa, string nomePessoa, string sobrenomePessoa, string enderecoPessoa, string telefonePessoa, DateTime dataNascimento)
//    {
//        cpf = cpfPessoa;
//        nome = nomePessoa;
//        nomeCompleto = nomePessoa + " " + sobrenomePessoa;
//        nascimento = dataNascimento;
//        endereco = enderecoPessoa;
//        telefone = telefonePessoa;
//    }

//    public void SetNomeCompleto(string nome, string sobrenome)
//    {
//        nomeCompleto = nome + " " + sobrenome;
//    }

//    public string GetNomeCompleto(string nome, string sobrenome)
//    {
//        return nomeCompleto;
//    }

//    // Criando o método para validar os dados
//    public bool CriticaDados()
//    {
//        var critica = cpf == null || nome == null || endereco == null || telefone == null;
//        if(critica)
//        {
//            Console.WriteLine("Campo não pode ser nulo");
//        }
//        return critica;
//    }
//}
