
using System;
using System.Collections.Generic;

public class Pedido
{
    private List<Produto> _produtos = new List<Produto>();
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    public double CalcularTotal()
    {
        double total = 0;

        foreach (Produto produto in _produtos)
        {
            total += produto.CalcularCusto();
        }

        if (_cliente.MoraNosEUA())
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    public string ObterEtiquetaEmbalagem()
    {
        string etiqueta = "ETIQUETA DE EMBALAGEM\n";

        foreach (Produto produto in _produtos)
        {
            etiqueta += $"Produto: {produto.ObterNome()} | ID: {produto.ObterId()}\n";
        }

        return etiqueta;
    }

    public string ObterEtiquetaEnvio()
    {
        string etiqueta = "ETIQUETA DE ENVIO\n";

        etiqueta += $"Cliente: {_cliente.ObterNome()}\n";
        etiqueta += _cliente.ObterEndereco().ObterEnderecoCompleto();

        return etiqueta;
    }
}
