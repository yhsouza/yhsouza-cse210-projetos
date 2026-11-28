// Classe derivada: acrescenta o título da redação.
public class TarefaRedacao : Tarefa
{
    private string _titulo;

    public TarefaRedacao(string nomeEstudante, string topico, string titulo)
        : base(nomeEstudante, topico)
    {
        _titulo = titulo;
    }

    public string ObterInformacoesRedacao()
    {
        // O nome do estudante vem da classe base, via método público.
        return $"{_titulo}, por {ObterNomeEstudante()}";
    }
}
