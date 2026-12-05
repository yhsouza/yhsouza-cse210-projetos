// Auto: Yan Hagassy Francisco Souza
// - O programa mantém um registro de quantas vezes cada atividade foi realizada
//   e do tempo total de prática (classe RegistroAtividades).
// - O registro é salvo no arquivo "registro.txt", então continua existindo
//   mesmo depois de fechar o programa.
// - Uma nova opção no menu ("Ver estatísticas") mostra esse registro.
// - Na atividade de reflexão, as perguntas não se repetem até todas serem usadas.
// - A duração digitada é validada (só aceita números inteiros maiores que zero).

// Ponto de entrada do programa: mostra o menu e chama a atividade escolhida
class Program
{
    static void Main(string[] args)
    {
        RegistroAtividades registro = new RegistroAtividades();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Ver estatísticas");
            Console.WriteLine("  5. Sair");
            Console.Write("Selecione uma opção do menu: ");

            string escolha = Console.ReadLine();

           
            Atividade atividade = null;

            switch (escolha)
            {
                case "1":
                    atividade = new AtividadeRespiracao();
                    break;
                case "2":
                    atividade = new AtividadeReflexao();
                    break;
                case "3":
                    atividade = new AtividadeListagem();
                    break;
                case "4":
                    registro.MostrarEstatisticas();
                    continue;
                case "5":
                    Console.WriteLine("Até a próxima!");
                    return;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    Thread.Sleep(1500);
                    continue;
            }

            
            atividade.Executar();

            
            registro.Registrar(atividade);
        }
    }
}
