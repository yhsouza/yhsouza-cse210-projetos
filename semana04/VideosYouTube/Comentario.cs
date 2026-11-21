using System;


// classe chamada comentário
public class Comentario
{
    public string _nome = "";
    public string _texto = "";

    // método que mostra o resultado do comentário
    public void Exibir()
    {
        Console.WriteLine($"Nome: {_nome}");
        Console.WriteLine($"Comentário: {_texto}");
    }
}