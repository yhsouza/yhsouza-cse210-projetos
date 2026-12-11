public class Natacao : Atividade
{
    private const double MetrosPorVolta = 50;   // piscina de 50 metros
    private int _voltas;

    public Natacao(DateTime data, int minutos, int voltas)
        : base("Natação", data, minutos)
    {
        _voltas = voltas;
    }

    public override double ObterDistancia()
    {
        // voltas × 50 metros, convertido para km
        return _voltas * MetrosPorVolta / 1000;
    }

    public override double ObterVelocidade()
    {
        return ObterDistancia() / ObterMinutos() * 60;
    }

    public override double ObterRitmo()
    {
        return ObterMinutos() / ObterDistancia();
    }
}
