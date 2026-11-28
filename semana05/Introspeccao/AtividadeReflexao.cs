// CLASSE FILHA: AtividadeReflexao "é uma" Atividade
public class AtividadeReflexao : Atividade
{
    // Dados que só esta atividade tem
    private List<string> _temas = new List<string>
    {
        "Pense em uma vez em que você defendeu outra pessoa.",
        "Pense em uma vez em que você fez algo realmente difícil.",
        "Pense em uma vez em que você ajudou alguém que precisava.",
        "Pense em uma vez em que você fez algo verdadeiramente altruísta."
    };

    private List<string> _perguntas = new List<string>
    {
        "Por que essa experiência foi significativa para você?",
        "Você já tinha feito algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou essa vez diferente de outras em que você não teve tanto sucesso?",
        "Qual é a sua parte favorita dessa experiência?",
        "O que você poderia aprender com essa experiência e aplicar em outras situações?",
        "O que você aprendeu sobre si mesmo com essa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    };

    private Random _aleatorio = new Random();

    public AtividadeReflexao()
        : base("Atividade de Reflexão",
               "Esta atividade ajudará você a refletir sobre momentos da sua vida em que " +
               "demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que " +
               "tem e como pode usá-lo em outros aspectos da sua vida.")
    {
    }

    protected override void ExecutarAtividade()
    {
        Console.WriteLine("Considere o seguinte tema:");
        Console.WriteLine();
        Console.WriteLine($" --- {_temas[_aleatorio.Next(_temas.Count)]} --- ");
        Console.WriteLine();
        Console.WriteLine("Quando tiver algo em mente, pressione Enter para continuar.");
        Console.ReadLine();

        Console.WriteLine("Agora reflita sobre cada uma das perguntas a seguir relacionadas a essa experiência.");
        Console.Write("Você pode começar em: ");
        MostrarContagemRegressiva(5);

        Console.Clear();

        // Copia as perguntas para não repetir nenhuma até usar todas
        List<string> restantes = new List<string>(_perguntas);
        DateTime fim = DateTime.Now.AddSeconds(Duracao);

        while (DateTime.Now < fim)
        {
            if (restantes.Count == 0)
            {
                restantes = new List<string>(_perguntas);
            }

            int indice = _aleatorio.Next(restantes.Count);
            Console.Write($"> {restantes[indice]} ");
            restantes.RemoveAt(indice);

            MostrarSpinner(10);
            Console.WriteLine();
        }
    }
}