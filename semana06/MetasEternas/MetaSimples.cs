public class MetaSimples : Meta
{
    private bool _concluida;

    public MetaSimples(string nome, string descricao, int pontos, bool concluida = false)
        : base(nome, descricao, pontos)
    {
        _concluida = concluida;
    }

    public override int RegistrarEvento()
    {
        if (_concluida)
        {
            return 0; 
        }

        _concluida = true;
        return ObterPontos();
    }

    public override bool EstaConcluida()
    {
        return _concluida;
    }

    public override string ObterTextoParaSalvar()
    {
        return $"MetaSimples:{ObterDadosBasicos()}|{_concluida}";
    }
}