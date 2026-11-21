
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Lista para armazenar todos os vídeos
        List<Video> videos = new List<Video>();

        // ==============================
        // VÍDEO 1
        // ==============================

        Video video1 = new Video();

        video1._titulo = "Aprendendo C# do Zero";
        video1._autor = "Canal de Programação";
        video1._duracao = 600;

        Comentario comentario1 = new Comentario();
        comentario1._nome = "Carlos";
        comentario1._texto = "Gostei muito da explicação!";

        Comentario comentario2 = new Comentario();
        comentario2._nome = "Maria";
        comentario2._texto = "Esse vídeo me ajudou bastante.";

        Comentario comentario3 = new Comentario();
        comentario3._nome = "Pedro";
        comentario3._texto = "Agora entendi como criar classes.";

        video1.AdicionarComentario(comentario1);
        video1.AdicionarComentario(comentario2);
        video1.AdicionarComentario(comentario3);

        videos.Add(video1);

        // ==============================
        // VÍDEO 2
        // ==============================

        Video video2 = new Video();

        video2._titulo = "Como Criar um Site";
        video2._autor = "Tecnologia Fácil";
        video2._duracao = 900;

        Comentario comentario4 = new Comentario();
        comentario4._nome = "Ana";
        comentario4._texto = "Muito bom para iniciantes!";

        Comentario comentario5 = new Comentario();
        comentario5._nome = "Lucas";
        comentario5._texto = "Consegui criar meu primeiro site.";

        Comentario comentario6 = new Comentario();
        comentario6._nome = "Fernanda";
        comentario6._texto = "Gostaria de mais aulas sobre HTML.";

        video2.AdicionarComentario(comentario4);
        video2.AdicionarComentario(comentario5);
        video2.AdicionarComentario(comentario6);

        videos.Add(video2);

        // ==============================
        // VÍDEO 3
        // ==============================

        Video video3 = new Video();

        video3._titulo = "Marketing Digital para Iniciantes";
        video3._autor = "Marketing na Prática";
        video3._duracao = 720;

        Comentario comentario7 = new Comentario();
        comentario7._nome = "Rafael";
        comentario7._texto = "Aprendi muito sobre anúncios.";

        Comentario comentario8 = new Comentario();
        comentario8._nome = "Juliana";
        comentario8._texto = "Explicação simples e objetiva.";

        Comentario comentario9 = new Comentario();
        comentario9._nome = "Bruno";
        comentario9._texto = "Vou aplicar essas estratégias.";

        video3.AdicionarComentario(comentario7);
        video3.AdicionarComentario(comentario8);
        video3.AdicionarComentario(comentario9);

        videos.Add(video3);

        // ==============================
        // VÍDEO 4
        // ==============================

        Video video4 = new Video();

        video4._titulo = "Inteligência Artificial no Trabalho";
        video4._autor = "Mundo da Tecnologia";
        video4._duracao = 840;

        Comentario comentario10 = new Comentario();
        comentario10._nome = "Beatriz";
        comentario10._texto = "Conteúdo muito interessante!";

        Comentario comentario11 = new Comentario();
        comentario11._nome = "Gustavo";
        comentario11._texto = "A inteligência artificial ajuda muito.";

        Comentario comentario12 = new Comentario();
        comentario12._nome = "Camila";
        comentario12._texto = "Quero aprender mais sobre IA.";

        video4.AdicionarComentario(comentario10);
        video4.AdicionarComentario(comentario11);
        video4.AdicionarComentario(comentario12);

        videos.Add(video4);

        // ==============================
        // EXIBIR TODOS OS VÍDEOS
        // ==============================

        Console.WriteLine("MONITOR DE VÍDEOS DO YOUTUBE");
        Console.WriteLine();

        foreach (Video video in videos)
        {
            video.Exibir();
            Console.WriteLine();
        }
    }
}
