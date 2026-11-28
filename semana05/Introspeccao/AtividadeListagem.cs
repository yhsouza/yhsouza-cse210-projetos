// CLASSE FILHA: AtividadeListagem "é uma" Atividade
public class AtividadeListagem : Atividade
{
    private List<string> _temas = new List<string>
    {
        "Quem são as pessoas que você valoriza?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou nesta semana?",
        "Quando você sentiu paz recentemente?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    private Random _aleatorio = new Random();

    public AtividadeListagem()
        : base("Atividade de Listagem",
               "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, " +
               "fazendo com que você liste o máximo de coisas que conseguir em uma determinada área.")
    {
    }

    protected override void ExecutarAtividade()
    {
        Console.WriteLine("Liste o máximo de respostas que conseguir para o seguinte tema:");
        Console.WriteLine($" --- {_temas[_aleatorio.Next(_temas.Count)]} --- ");
        Console.Write("Você pode começar em: ");
        MostrarContagemRegressiva(5);
        Console.WriteLine();

        List<string> itens = new List<string>();
        DateTime fim = DateTime.Now.AddSeconds(Duracao);

        while (DateTime.Now < fim)
        {
            Console.Write("> ");
            string item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                itens.Add(item);
            }
        }

        Console.WriteLine($"Você listou {itens.Count} itens!");
    }
}