public class MetaChecklist : Meta
{
    private int _vezesFeitas;
    private int _vezesNecessarias;
    private int _bonus;

    public MetaChecklist(string nome, string descricao, int pontos,
                         int vezesNecessarias, int bonus, int vezesFeitas = 0)
        : base(nome, descricao, pontos)
    {
        _vezesNecessarias = vezesNecessarias;
        _bonus = bonus;
        _vezesFeitas = vezesFeitas;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            return 0;
        }

        _vezesFeitas++;

        if (EstaConcluida())
        {
            Console.WriteLine($"*** BÔNUS! Você completou a meta e ganhou mais {_bonus} pontos! ***");
            return ObterPontos() + _bonus;
        }

        return ObterPontos();
    }

    public override bool EstaConcluida()
    {
        return _vezesFeitas >= _vezesNecessarias;
    }

    
    public override string ObterDetalhes()
    {
        return $"{base.ObterDetalhes()} -- Concluída {_vezesFeitas}/{_vezesNecessarias} vezes";
    }

    public override string ObterTextoParaSalvar()
    {
        return $"MetaChecklist:{ObterDadosBasicos()}|{_bonus}|{_vezesNecessarias}|{_vezesFeitas}";
    }
}