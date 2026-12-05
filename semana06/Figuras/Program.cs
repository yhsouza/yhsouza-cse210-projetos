class Program
{
    static void Main(string[] args)
    {
        
        List<Figura> figuras = new List<Figura>();

        figuras.Add(new Quadrado("Vermelho", 3));
        figuras.Add(new Retangulo("Azul", 4, 5));
        figuras.Add(new Circulo("Verde", 6));
        figuras.Add(new Quadrado("Amarelo", 7.5));
        
        foreach (Figura figura in figuras)
        {
            string cor = figura.ObterCor();
            double area = figura.ObterArea();

            Console.WriteLine($"A figura {cor} ({figura.GetType().Name}) tem área de {area:F2}.");
        }
    }
}
