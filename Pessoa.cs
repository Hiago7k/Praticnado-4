namespace Praticnado_4;

abstract class Pessoa
{
    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    public string Nome { get;  }
    public int Idade { get; }
}
