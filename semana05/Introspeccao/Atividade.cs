public class Atividade
{
    
    public string Nome { get; protected set; }
    public string Descricao { get; protected set; }
    public int Duracao { get; protected set; }   

   
    public Atividade(string nome, string descricao)
    {
        Nome = nome;
        Descricao = descricao;
    }

    
    public void Executar()
    {
        MostrarMensagemInicial();
        ExecutarAtividade();      
        MostrarMensagemFinal();
    }

    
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

    
    public void MostrarSpinner(int segundos)
    {
        string[] quadros = { "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int i = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(quadros[i % quadros.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");   
            i++;
        }
    }

    
    public void MostrarContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            
            string apagar = new string('\b', i.ToString().Length);
            Console.Write(apagar + new string(' ', i.ToString().Length) + apagar);
        }
    }
}