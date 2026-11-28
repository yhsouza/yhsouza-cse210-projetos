// CLASSE FILHA: AtividadeRespiracao "é uma" Atividade
public class AtividadeRespiracao : Atividade
{
    // ": base(...)" chama o construtor da classe pai passando nome e descrição
    public AtividadeRespiracao()
        : base("Atividade de Respiração",
               "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. " +
               "Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    // "override" = substitui o método vazio da classe pai pela versão da respiração
    protected override void ExecutarAtividade()
    {
        DateTime fim = DateTime.Now.AddSeconds(Duracao);

        while (DateTime.Now < fim)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");
            MostrarContagemRegressiva(4);

            Console.WriteLine();
            Console.Write("Expire... ");
            MostrarContagemRegressiva(6);
            Console.WriteLine();
        }
    }
}