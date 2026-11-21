
//Autor: Yan Hagassy 
//Objetivo do programa: Sistema de pedidos de produtos

using System;

class Program
{
    static void Main()
    {
        // ==================================
        // PEDIDO 1 - CLIENTE NOS EUA
        // ==================================

        Endereco endereco1 = new Endereco(
            "123 Main Street",
            "Orlando",
            "Florida",
            "USA"
        );

        Cliente cliente1 = new Cliente("Carlos", endereco1);

        Pedido pedido1 = new Pedido(cliente1);

        Produto produto1 = new Produto("Mouse", "P001", 15, 2);
        Produto produto2 = new Produto("Teclado", "P002", 40, 1);
        Produto produto3 = new Produto("Monitor", "P003", 150, 1);

        pedido1.AdicionarProduto(produto1);
        pedido1.AdicionarProduto(produto2);
        pedido1.AdicionarProduto(produto3);

        // ==================================
        // PEDIDO 2 - CLIENTE NO BRASIL
        // ==================================

        Endereco endereco2 = new Endereco(
            "Rua das Flores, 250",
            "São Paulo",
            "SP",
            "Brasil"
        );

        Cliente cliente2 = new Cliente("Mariana", endereco2);

        Pedido pedido2 = new Pedido(cliente2);

        Produto produto4 = new Produto("Notebook", "P004", 800, 1);
        Produto produto5 = new Produto("Fone de Ouvido", "P005", 50, 2);
        Produto produto6 = new Produto("Webcam", "P006", 70, 1);

        pedido2.AdicionarProduto(produto4);
        pedido2.AdicionarProduto(produto5);
        pedido2.AdicionarProduto(produto6);

        // ==================================
        // EXIBIR PEDIDO 1
        // ==================================

        Console.WriteLine("==================================");
        Console.WriteLine("PEDIDO 1 - ESTADOS UNIDOS");
        Console.WriteLine("==================================");

        Console.WriteLine(pedido1.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido1.ObterEtiquetaEnvio());

        Console.WriteLine();
        Console.WriteLine($"TOTAL: ${pedido1.CalcularTotal():F2}");

        // ==================================
        // EXIBIR PEDIDO 2
        // ==================================

        Console.WriteLine();
        Console.WriteLine("==================================");
        Console.WriteLine("PEDIDO 2 - BRASIL");
        Console.WriteLine("==================================");

        Console.WriteLine(pedido2.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido2.ObterEtiquetaEnvio());

        Console.WriteLine();
        Console.WriteLine($"TOTAL: ${pedido2.CalcularTotal():F2}");
    }
}
