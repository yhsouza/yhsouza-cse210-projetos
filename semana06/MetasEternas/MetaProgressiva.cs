public class MetaProgressiva : Meta
{
    private int _alvo;          
    private int _progresso;     
    private string _unidade;   
    private int _bonus;

    public MetaProgressiva(string nome, string descricao, int pontosPorUnidade,
                           int alvo, string unidade, int bonus, int progresso = 0)
        : base(nome, descricao, pontosPorUnidade)
    {
        _alvo = alvo;
        _unidade = unidade;
        _bonus = bonus;
        _progresso = progresso;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            return 0;
        }

        int avanco = LerAvanco();

        int faltavam = _alvo - _progresso;
        if (avanco > faltavam)
        {
            avanco = faltavam;
        }

        _progresso += avanco;
        int ganhos = avanco * ObterPontos();

        Console.WriteLine($"Progresso: {_progresso}/{_alvo} {_unidade} {ObterBarra()}");

        if (EstaConcluida())
        {
            Console.WriteLine($"*** META GRANDE ALCANÇADA! Bônus de {_bonus} pontos! ***");
            ganhos += _bonus;
        }

        return ganhos;
    }

    public override bool EstaConcluida()
    {
        return _progresso >= _alvo;
    }

    public override string ObterDetalhes()
    {
        return $"{base.ObterDetalhes()} -- {_progresso}/{_alvo} {_unidade} {ObterBarra()}";
    }

    public override string ObterTextoParaSalvar()
    {
        return $"MetaProgressiva:{ObterDadosBasicos()}|{_alvo}|{_unidade}|{_bonus}|{_progresso}";
    }

    private string ObterBarra()
    {
        const int tamanho = 10;
        int porcentagem = _progresso * 100 / _alvo;
        int cheios = _progresso * tamanho / _alvo;
        string barra = new string('#', cheios) + new string('-', tamanho - cheios);
        return $"[{barra}] {porcentagem}%";
    }

    private int LerAvanco()
    {
        while (true)
        {
            Console.Write($"Quantos {_unidade} você avançou? ");
            if (int.TryParse(Console.ReadLine(), out int avanco) && avanco > 0)
            {
                return avanco;
            }
            Console.WriteLine("Digite um número inteiro maior que zero.");
        }
    }
}