// Autor: Yan Hagassy Francisco Souza   
// Objetivo do programa: O programa é um aplicativo que oferece oportunidades de reflexão ao usuário.

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Sair");
            Console.Write("Selecione uma opção do menu: ");

            string escolha = Console.ReadLine();

            // Variável do tipo da classe PAI guardando um objeto de uma classe FILHA.
            // Isso só funciona por causa da herança (é o polimorfismo).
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
                    Console.WriteLine("Até a próxima!");
                    return;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    Thread.Sleep(1500);
                    continue;
            }

            // Mesmo comando para as três atividades; cada uma faz a sua parte
            atividade.Executar();
        }
    }
}