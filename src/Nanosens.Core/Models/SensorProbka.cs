namespace Nanosens.Core.Models;

public class SensorProbka
{
    public int NumerKanalu { get; }
    public DateTime Czas { get; }
    public double SurowaWartosc { get; }
    public double WartoscSkalibrowana { get; }
    public double WartoscPrzefiltrowana { get; }
    public string Jednostka { get; }

    public SensorProbka(
        int numerKanalu,
        DateTime czas,
        double surowaWartosc,
        double wartoscSkalibrowana,
        double wartoscPrzefiltrowana,
        string jednostka)
    {
        NumerKanalu = numerKanalu;
        Czas = czas;
        SurowaWartosc = surowaWartosc;
        WartoscSkalibrowana = wartoscSkalibrowana;
        WartoscPrzefiltrowana = wartoscPrzefiltrowana;
        Jednostka = jednostka;
    }
}