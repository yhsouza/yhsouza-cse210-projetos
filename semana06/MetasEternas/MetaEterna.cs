public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return ObterPontos();   // ganha pontos todas as vezes
    }

    public override bool EstaConcluida()
    {
        return false;           // nunca é concluída
    }

    public override string ObterTextoParaSalvar()
    {
        return $"MetaEterna:{ObterDadosBasicos()}";
    }
}