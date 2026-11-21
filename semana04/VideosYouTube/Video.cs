using System;
using System.Collections.Generic;

public class Video
{
    public string _titulo = "";
    public string _autor = "";
    public int _duracao;

    public List<Comentario> _comentarios = new List<Comentario>();
    public void AdicionarComentario(Comentario comentario)
    {
        _comentarios.Add(comentario);
    }
    public int ContarComentarios()
    {
        return _comentarios.Count;
    }

    public void Exibir()
    {
        Console.WriteLine($"Título: {_titulo}");
        Console.WriteLine($"Autor: {_autor}");
        Console.WriteLine($"Duração: {_duracao} segundos");
        Console.WriteLine($"Número de comentários: {ContarComentarios()}");

        Console.WriteLine("\nComentários:");

        foreach (Comentario comentario in _comentarios)
        {
            comentario.Exibir();
            Console.WriteLine();
        }
    }
}