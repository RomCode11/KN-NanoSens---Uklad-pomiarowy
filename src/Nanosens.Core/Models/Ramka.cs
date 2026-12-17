namespace Nanosens.Core.Models;

public class Ramka
{
    public int NumerSekwencyjny { get; }
    public double[] Wartosci { get; }
    public DateTime Czas { get; }

    public Ramka(int numerSekwencyjny, double[] wartosci, DateTime czas)
    {
        NumerSekwencyjny = numerSekwencyjny;
        Wartosci = wartosci;
        Czas = czas;
    }
}