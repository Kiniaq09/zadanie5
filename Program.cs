using System;

class CzasTrwania
{
    private int sekundy;

    public CzasTrwania(int s)
    {
        if (s < 0) s = 0;
        sekundy = s;
    }

    public CzasTrwania(int h, int m, int s)
    {
        sekundy = h * 3600 + m * 60 + s;
        if (sekundy < 0) sekundy = 0;
    }

    public CzasTrwania Dodaj(CzasTrwania inny)
    {
        return new CzasTrwania(sekundy + inny.sekundy);
    }

    public CzasTrwania Odejmij(CzasTrwania inny)
    {
        int wynik = sekundy - inny.sekundy;
        if (wynik < 0) wynik = 0;
        return new CzasTrwania(wynik);
    }

    public double NaMinuty()
    {
        return sekundy / 60.0;
    }

    public override string ToString()
    {
        int h = sekundy / 3600;
        int m = (sekundy % 3600) / 60;
        int s = sekundy % 60;
        return h + ":" + m + ":" + s;
    }

    public static CzasTrwania operator +(CzasTrwania a, CzasTrwania b)
    {
        return a.Dodaj(b);
    }

    public static CzasTrwania operator -(CzasTrwania a, CzasTrwania b)
    {
        return a.Odejmij(b);
    }

    public static bool operator >(CzasTrwania a, CzasTrwania b)
    {
        return a.sekundy > b.sekundy;
    }

    public static bool operator <(CzasTrwania a, CzasTrwania b)
    {
        return a.sekundy < b.sekundy;
    }
}

class zadanie5
{
    static void Main()
    {
        CzasTrwania t1 = new CzasTrwania(45);
        CzasTrwania t2 = new CzasTrwania(1, 20, 0);
        CzasTrwania t3 = new CzasTrwania(0, 2, 30);

        Console.WriteLine(t1);
        Console.WriteLine(t2);
        Console.WriteLine(t3);

        Console.WriteLine(t1 + t3);
        Console.WriteLine(t2 - t3);

        Console.WriteLine(t2 > t3);

        Console.WriteLine(t3.NaMinuty());
    }
}
