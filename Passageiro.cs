namespace Praticnado_4;

internal class Passageiro : Pessoa
{
    public int QuantidadeBilhetes { get; }
    public Passageiro(string nome, int idade, int quantidadebilhetes)
        :base(nome, idade)
    {
        QuantidadeBilhetes = quantidadebilhetes;   
    }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Passageiro: {Nome} - {Idade} - Bilhets {QuantidadeBilhetes}");
    }

}
