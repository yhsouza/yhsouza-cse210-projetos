// CLASSE BASE (classe "pai")
// Tudo o que as três atividades têm em comum fica aqui:
// nome, descrição, duração, mensagem inicial, mensagem final e as animações.
// As classes filhas herdam tudo isso e só escrevem o que é diferente.
public class Atividade
{
    // Propriedades (o que toda atividade TEM)
    // "protected set" = só esta classe e as filhas podem alterar o valor
    public string Nome { get; protected set; }
    public string Descricao { get; protected set; }
    public int Duracao { get; protected set; }   // em segundos

    // Construtor: roda quando a atividade é criada com "new"
    public Atividade(string nome, string descricao)
    {
        Nome = nome;
        Descricao = descricao;
    }

    // Método que roda a atividade inteira: início -> parte específica -> fim
    public void Executar()
    {
        MostrarMensagemInicial();
        ExecutarAtividade();      // cada filha faz a sua versão deste método
        MostrarMensagemFinal();
    }

    // "virtual" + "protected": as filhas devem sobrescrever (override) este método
    protected virtual void ExecutarAtividade()
    {
    }

    public void MostrarMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo à {Nome}.");
        Console.WriteLine();
        Console.WriteLine(Descricao);
        Console.WriteLine();

        Duracao = LerDuracao();

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        MostrarSpinner(4);
        Console.WriteLine();
    }

    public void MostrarMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem!!");
        MostrarSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"Você completou mais {Duracao} segundos da {Nome}.");
        MostrarSpinner(4);
    }

    // Pergunta a duração e só aceita um número inteiro maior que zero
    private int LerDuracao()
    {
        while (true)
        {
            Console.Write("Por quantos segundos você gostaria de fazer esta atividade? ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int segundos) && segundos > 0)
            {
                return segundos;
            }

            Console.WriteLine("Por favor, digite um número inteiro maior que zero.");
        }
    }

    // Animação de "spinner" girando: | / - \
    public void MostrarSpinner(int segundos)
    {
        string[] quadros = { "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int i = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(quadros[i % quadros.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");   // apaga o caractere anterior
            i++;
        }
    }

    // Contagem regressiva: 5 4 3 2 1
    public void MostrarContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            // apaga o número (pode ter mais de um dígito)
            string apagar = new string('\b', i.ToString().Length);
            Console.Write(apagar + new string(' ', i.ToString().Length) + apagar);
        }
    }
}