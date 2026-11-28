// Classe derivada: acrescenta capítulo e problemas.
public class TarefaMatematica : Tarefa
{
    private string _capitulo;
    private string _problemas;

    public TarefaMatematica(string nomeEstudante, string topico, string capitulo, string problemas)
        : base(nomeEstudante, topico)
    {
        _capitulo = capitulo;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        return $"Capítulo {_capitulo} Problemas {_problemas}";
    }
}
