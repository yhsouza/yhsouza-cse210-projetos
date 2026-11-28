// Classe base: guarda o que é comum a todas as tarefas de casa.
public class Tarefa
{
    private string _nomeEstudante;
    private string _topico;

    public Tarefa(string nomeEstudante, string topico)
    {
        _nomeEstudante = nomeEstudante;
        _topico = topico;
    }

    // As classes derivadas não acessam _nomeEstudante diretamente (é private),
    // então expomos um método para obtê-lo.
    public string ObterNomeEstudante()
    {
        return _nomeEstudante;
    }

    public string ObterTopico()
    {
        return _topico;
    }

    public string ObterResumo()
    {
        return $"{_nomeEstudante} - {_topico}";
    }
}
