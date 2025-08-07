using System;
using System.Collections.Generic;
using System.Linq;

var pessoaList = new List<Pessoa>
{
    new Pessoa(876456789, "Joao", "Rua 1", "123456789"),
    new Pessoa(445756856, "Maria", "Rua 2", "837496123"),
    new Pessoa(567890123, "Jose", "Rua 3", "345678901"),
    new Pessoa(345678901, "Ana", "Rua 4", "901234567"),
    new Pessoa(123456789, "Pedro", "Rua 5", "678901234"),
    new Pessoa(901234567, "Paula", "Rua 6", "456789012")
};
        Console.WriteLine("Os dados estão corretos:");
        foreach (var pessoa in pessoaList)
        {
            if (!pessoa.CriticaDados())
            {
                Console.WriteLine($"\nO CPF da {pessoa.Nome} é {pessoa.Cpf}, seu endereço é {pessoa.Endereco} e seu telefone é {pessoa.Telefone}");
            }
        }

public class Pessoa
{
    public int? Cpf { get; set; }
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Telefone { get; set; }

    public Pessoa(int cpf, string nome, string endereco, string telefone)
    {
        Cpf = cpf;
        Nome = nome;
        Endereco = endereco;
        Telefone = telefone;
    }

    // Como simular o CPF nulo na lista de pessoas ?
    public bool CriticaDados()
    {
        var critica = Cpf == null || Nome == null || Endereco == null || Telefone == null;

        if (critica)
        {
            Console.WriteLine("Campo não pode ser nulo");
            return true; // indicando que há erro
        }

        return false; // dados OK
    }
}