public class MetaNegativa : Meta
{
    public MetaNegativa(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        Console.WriteLine("Tudo bem, amanhã é um novo dia. Continue tentando!");
        return -ObterPontos();   // pontos negativos
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    
    public override string ObterDetalhes()
    {
        return $"[!] {ObterNome()} ({ObterDescricao()}) -- evitar: -{ObterPontos()} pontos";
    }

    public override string ObterTextoParaSalvar()
    {
        return $"MetaNegativa:{ObterDadosBasicos()}";
    }
}