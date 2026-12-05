public class AtividadeRespiracao : Atividade
{
    
    public AtividadeRespiracao()
        : base("Atividade de Respiração",
               "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. " +
               "Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    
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