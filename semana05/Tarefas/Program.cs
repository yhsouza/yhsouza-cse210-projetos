using System;

class Program
{
    static void Main(string[] args)
    {
        // Teste da classe base
        Tarefa tarefa = new Tarefa("Samuel Bennett", "Multiplicação");
        Console.WriteLine(tarefa.ObterResumo());
        Console.WriteLine();

        // Teste da tarefa de matemática
        TarefaMatematica matematica = new TarefaMatematica("Roberto Rodriguez", "Frações", "7.3", "8-19");
        Console.WriteLine(matematica.ObterResumo());
        Console.WriteLine(matematica.ObterListaDeTarefas());
        Console.WriteLine();

        // Teste da tarefa de redação
        TarefaRedacao redacao = new TarefaRedacao("Mary Waters", "História da Europa", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(redacao.ObterResumo());
        Console.WriteLine(redacao.ObterInformacoesRedacao());
    }
}
