using System.Globalization;

public abstract class Atividade
{
    // ENCAPSULAMENTO: variáveis membro privadas
    private DateTime _data;
    private int _minutos;
    private string _nome;

    public Atividade(string nome, DateTime data, int minutos)
    {
        _nome = nome;
        _data = data;
        _minutos = minutos;
    }

    public int ObterMinutos()
    {
        return _minutos;
    }

    
    public abstract double ObterDistancia();   // em km
    public abstract double ObterVelocidade();  // em km/h
    public abstract double ObterRitmo();       // em minutos por km

   
    public string ObterResumo()
    {
       
        CultureInfo cultura = CultureInfo.InvariantCulture;

        string data = _data.ToString("dd MMM yyyy", cultura);
        string distancia = ObterDistancia().ToString("0.0", cultura);
        string velocidade = ObterVelocidade().ToString("0.0", cultura);
        string ritmo = ObterRitmo().ToString("0.00", cultura);

        return $"{data} {_nome} ({_minutos} min): Distância {distancia} km, " +
               $"Velocidade: {velocidade} km/h, Ritmo: {ritmo} min por km";
    }
}