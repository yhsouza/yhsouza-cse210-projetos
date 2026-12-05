
public class GerenciadorMetas
{
    private List<Meta> _metas = new List<Meta>();
    private int _pontuacao = 0;

    
    private const int PontosPorNivel = 1000;
    private string[] _titulos =
    {
        "Aprendiz Esforçado",
        "Discípulo Dedicado",
        "Guardião Fiel",
        "Unicórnio Ninja",
        "Mestre das Metas",
        "Herói Eterno"
    };

    public void Iniciar()
    {
        while (true)
        {
            Console.WriteLine();
            MostrarPontuacao();
            Console.WriteLine();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Criar nova meta");
            Console.WriteLine("  2. Listar metas");
            Console.WriteLine("  3. Salvar metas");
            Console.WriteLine("  4. Carregar metas");
            Console.WriteLine("  5. Registrar evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");

            switch (Console.ReadLine())
            {
                case "1": CriarMeta(); break;
                case "2": ListarMetas(); break;
                case "3": SalvarMetas(); break;
                case "4": CarregarMetas(); break;
                case "5": RegistrarEvento(); break;
                case "6": return;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    private void MostrarPontuacao()
    {
        int nivel = ObterNivel();
        string titulo = _titulos[Math.Min(nivel - 1, _titulos.Length - 1)];
        int faltam = PontosPorNivel - (Math.Max(_pontuacao, 0) % PontosPorNivel);

        Console.WriteLine($"Você tem {_pontuacao} pontos.");
        Console.WriteLine($"Nível {nivel} - {titulo} ({faltam} pontos para o próximo nível)");
    }

    private int ObterNivel()
    {
        return Math.Max(_pontuacao, 0) / PontosPorNivel + 1;
    }

    private void CriarMeta()
    {
        Console.WriteLine("Os tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Checklist");
        Console.WriteLine("  4. Meta Negativa (mau hábito a evitar)");
        Console.WriteLine("  5. Meta Progressiva (avançar aos poucos rumo a uma meta grande)");
        Console.Write("Que tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        if (tipo != "1" && tipo != "2" && tipo != "3" && tipo != "4" && tipo != "5")
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine();
        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine();

        
        string unidade = "";
        if (tipo == "5")
        {
            Console.Write("Em que unidade você mede o progresso (ex.: km, páginas, horas)? ");
            unidade = Console.ReadLine().Replace("|", "").Trim();
        }

        string perguntaPontos;
        if (tipo == "4")
        {
            perguntaPontos = "Quantos pontos você perde cada vez que cair nesse hábito? ";
        }
        else if (tipo == "5")
        {
            perguntaPontos = $"Quantos pontos você ganha por cada {unidade}? ";
        }
        else
        {
            perguntaPontos = "Qual é a quantidade de pontos associada a esta meta? ";
        }
        int pontos = LerNumero(perguntaPontos);

        
        Meta meta;

        if (tipo == "1")
        {
            meta = new MetaSimples(nome, descricao, pontos);
        }
        else if (tipo == "2")
        {
            meta = new MetaEterna(nome, descricao, pontos);
        }
        else if (tipo == "3")
        {
            int vezes = LerNumero("Quantas vezes essa meta precisa ser cumprida para receber o bônus? ");
            int bonus = LerNumero("Qual é o bônus por cumpri-la tantas vezes? ");
            meta = new MetaChecklist(nome, descricao, pontos, vezes, bonus);
        }
        else if (tipo == "4")
        {
            meta = new MetaNegativa(nome, descricao, pontos);
        }
        else
        {
            int alvo = 0;
            while (alvo <= 0)
            {
                alvo = LerNumero($"Quantos {unidade} você precisa alcançar no total? ");
            }
            int bonus = LerNumero("Qual é o bônus ao alcançar a meta inteira? ");
            meta = new MetaProgressiva(nome, descricao, pontos, alvo, unidade, bonus);
        }

        _metas.Add(meta);
        Console.WriteLine("Meta criada!");
    }

    private void ListarMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas.");
            return;
        }

        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhes()}");
        }
    }

    private void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas.");
            return;
        }

        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
        }

        int escolha = LerNumero("Qual meta você realizou? ");

        if (escolha < 1 || escolha > _metas.Count)
        {
            Console.WriteLine("Número de meta inválido.");
            return;
        }

        Meta meta = _metas[escolha - 1];

        if (meta.EstaConcluida())
        {
            Console.WriteLine("Essa meta já foi concluída. Que tal criar uma nova?");
            return;
        }

        int nivelAntes = ObterNivel();

        
        int ganhos = meta.RegistrarEvento();
        _pontuacao += ganhos;

        if (ganhos >= 0)
        {
            Console.WriteLine($"Parabéns! Você ganhou {ganhos} pontos!");
        }
        else
        {
            Console.WriteLine($"Você perdeu {-ganhos} pontos.");
        }

        Console.WriteLine($"Agora você tem {_pontuacao} pontos.");

        if (ObterNivel() > nivelAntes)
        {
            Console.WriteLine();
            Console.WriteLine("**************************************");
            Console.WriteLine($"   SUBIU DE NÍVEL! Agora você é nível {ObterNivel()}!");
            Console.WriteLine("**************************************");
        }
    }

    private void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para salvar? ");
        string arquivo = Console.ReadLine();

        List<string> linhas = new List<string>();
        linhas.Add(_pontuacao.ToString());   

        foreach (Meta meta in _metas)
        {
            linhas.Add(meta.ObterTextoParaSalvar());   
        }

        File.WriteAllLines(arquivo, linhas);
        Console.WriteLine("Metas salvas!");
    }

    private void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para carregar? ");
        string arquivo = Console.ReadLine();

        if (!File.Exists(arquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(arquivo);
        _metas.Clear();
        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] tipoEDados = linhas[i].Split(':', 2);
            string tipo = tipoEDados[0];
            string[] d = tipoEDados[1].Split('|');

            string nome = d[0];
            string descricao = d[1];
            int pontos = int.Parse(d[2]);

            switch (tipo)
            {
                case "MetaSimples":
                    _metas.Add(new MetaSimples(nome, descricao, pontos, bool.Parse(d[3])));
                    break;
                case "MetaEterna":
                    _metas.Add(new MetaEterna(nome, descricao, pontos));
                    break;
                case "MetaChecklist":
                    _metas.Add(new MetaChecklist(nome, descricao, pontos,
                        vezesNecessarias: int.Parse(d[4]), bonus: int.Parse(d[3]),
                        vezesFeitas: int.Parse(d[5])));
                    break;
                case "MetaNegativa":
                    _metas.Add(new MetaNegativa(nome, descricao, pontos));
                    break;
                case "MetaProgressiva":
                    _metas.Add(new MetaProgressiva(nome, descricao, pontos,
                        alvo: int.Parse(d[3]), unidade: d[4], bonus: int.Parse(d[5]),
                        progresso: int.Parse(d[6])));
                    break;
            }
        }

        Console.WriteLine("Metas carregadas!");
    }

    private int LerNumero(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta);
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 0)
            {
                return numero;
            }
            Console.WriteLine("Digite um número inteiro (0 ou maior).");
        }
    }
}