// EXTRA (indo além dos requisitos):
// Guarda quantas vezes cada atividade foi feita e quantos segundos no total.
// Os dados ficam salvos no arquivo "registro.txt", então não se perdem
// quando o programa é fechado.
public class RegistroAtividades
{
    private const string ArquivoRegistro = "registro.txt";

    // Dicionário: o nome da atividade é a "chave", e o valor é a contagem / segundos
    private Dictionary<string, int> _vezes = new Dictionary<string, int>();
    private Dictionary<string, int> _segundos = new Dictionary<string, int>();

    public RegistroAtividades()
    {
        Carregar();
    }

    // Chamado sempre que uma atividade termina
    public void Registrar(Atividade atividade)
    {
        if (!_vezes.ContainsKey(atividade.Nome))
        {
            _vezes[atividade.Nome] = 0;
            _segundos[atividade.Nome] = 0;
        }

        _vezes[atividade.Nome]++;
        _segundos[atividade.Nome] += atividade.Duracao;

        Salvar();
    }

    public void MostrarEstatisticas()
    {
        Console.Clear();
        Console.WriteLine("=== Suas estatísticas ===");
        Console.WriteLine();

        if (_vezes.Count == 0)
        {
            Console.WriteLine("Você ainda não completou nenhuma atividade.");
        }
        else
        {
            int totalVezes = 0;
            int totalSegundos = 0;

            foreach (string nome in _vezes.Keys)
            {
                Console.WriteLine($"{nome}: {_vezes[nome]} vez(es), {FormatarTempo(_segundos[nome])}");
                totalVezes += _vezes[nome];
                totalSegundos += _segundos[nome];
            }

            Console.WriteLine();
            Console.WriteLine($"Total: {totalVezes} atividade(s), {FormatarTempo(totalSegundos)} de prática.");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione Enter para voltar ao menu.");
        Console.ReadLine();
    }

    // Transforma 125 segundos em "2 min 5 s"
    private string FormatarTempo(int segundos)
    {
        int minutos = segundos / 60;
        int resto = segundos % 60;
        return minutos > 0 ? $"{minutos} min {resto} s" : $"{resto} s";
    }

    
    private void Salvar()
    {
        List<string> linhas = new List<string>();

        foreach (string nome in _vezes.Keys)
        {
            linhas.Add($"{nome}|{_vezes[nome]}|{_segundos[nome]}");
        }

        File.WriteAllLines(ArquivoRegistro, linhas);
    }

    private void Carregar()
    {
        if (!File.Exists(ArquivoRegistro))
        {
            return;   
        }

        foreach (string linha in File.ReadAllLines(ArquivoRegistro))
        {
            string[] partes = linha.Split('|');

            if (partes.Length == 3
                && int.TryParse(partes[1], out int vezes)
                && int.TryParse(partes[2], out int segundos))
            {
                _vezes[partes[0]] = vezes;
                _segundos[partes[0]] = segundos;
            }
        }
    }
}
