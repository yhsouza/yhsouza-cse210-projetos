using System.Net.Http.Headers;

public class Figura
{
    private string _cor;

    public Figura(String cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string Cor)
    {
        _cor = Cor;
    }

    public virtual double ObterArea()
    {
        return 0;
    }
}