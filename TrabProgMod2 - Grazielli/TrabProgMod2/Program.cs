using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("TESTANDO CLASSE (com return/estático)");
        var c1 = new LocalClasseCReturn(10, 20);
        var c1Nova = LocalClasseCReturn.MoverNorte(c1, 100);
        Console.WriteLine($"Original: Lat={c1.Latitude}, Lon={c1.Longitude}");
        Console.WriteLine($"Nova:     Lat={c1Nova.Latitude}, Lon={c1Nova.Longitude}");
        Console.WriteLine();

        Console.WriteLine("TESTANDO CLASSE (sem return/estático)");
        var c2 = new LocalClasseSReturn(10, 20);
        LocalClasseSReturn.MoverLeste(c2, 300);
        Console.WriteLine($"Alterada: Lat={c2.Latitude}, Lon={c2.Longitude}");
        Console.WriteLine();

        Console.WriteLine("TESTANDO STRUCT (com return/estático)");
        var s1 = new LocalStructCReturn(10, 20);
        s1 = LocalStructCReturn.MoverOeste(s1, 400);
        Console.WriteLine($"Struct s1: Lat={s1.Latitude}, Lon={s1.Longitude}");
        Console.WriteLine();

        Console.WriteLine("TESTANDO STRUCT (sem return/estático com ref)");
        var s2 = new LocalStructSReturn(0, 0);
        LocalStructSReturn.MoverSul(ref s2, 200);
        Console.WriteLine($"Struct s2: Lat={s2.Latitude}, Lon={s2.Longitude}");
        Console.WriteLine();

        Console.WriteLine("TESTANDO STRUCT COM REF (função externa)");
        var s3 = new LocalStructSReturn(0, 0);
        MoverNorte(ref s3, 250);
        Console.WriteLine($"Struct s3: Lat={s3.Latitude}, Lon={s3.Longitude}");
        Console.WriteLine();
    }
    public static decimal AjustarLatitude(decimal lat)
    {
        if (lat > 90)
            return -90 + (lat - 90);
        if (lat < -90)
            return 90 - (-90 - lat);
        return lat;
    }
    public static decimal AjustarLongitude(decimal lon)
    {
        if (lon > 180)
            return -180 + (lon - 180);
        if (lon < -180)
            return 180 - (-180 - lon);
        return lon;
    }

    public static void MoverNorte(ref LocalStructSReturn loc, decimal valor)
    {
        loc.Latitude = AjustarLatitude(loc.Latitude + valor);
    }
}

public class LocalClasseCReturn
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public LocalClasseCReturn(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    public static LocalClasseCReturn MoverNorte(LocalClasseCReturn loc, decimal valor)
    {
        return new LocalClasseCReturn(
            Program.AjustarLatitude(loc.Latitude + valor),
            loc.Longitude
        );
    }

    public static LocalClasseCReturn MoverSul(LocalClasseCReturn loc, decimal valor)
    {
        return MoverNorte(loc, -valor);
    }

    public static LocalClasseCReturn MoverLeste(LocalClasseCReturn loc, decimal valor)
    {
        return new LocalClasseCReturn(
            loc.Latitude,
            Program.AjustarLongitude(loc.Longitude + valor)
        );
    }

    public static LocalClasseCReturn MoverOeste(LocalClasseCReturn loc, decimal valor)
    {
        return MoverLeste(loc, -valor);
    }
}

public class LocalClasseSReturn
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public LocalClasseSReturn(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    public static void MoverNorte(LocalClasseSReturn loc, decimal valor)
    {
        loc.Latitude = Program.AjustarLatitude(loc.Latitude + valor);
    }

    public static void MoverSul(LocalClasseSReturn loc, decimal valor)
    {
        MoverNorte(loc, -valor);
    }

    public static void MoverLeste(LocalClasseSReturn loc, decimal valor)
    {
        loc.Longitude = Program.AjustarLongitude(loc.Longitude + valor);
    }

    public static void MoverOeste(LocalClasseSReturn loc, decimal valor)
    {
        MoverLeste(loc, -valor);
    }
}

public struct LocalStructCReturn
{
    public decimal Latitude;
    public decimal Longitude;

    public LocalStructCReturn(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    public static LocalStructCReturn MoverNorte(LocalStructCReturn loc, decimal valor)
    {
        return new LocalStructCReturn(
            Program.AjustarLatitude(loc.Latitude + valor),
            loc.Longitude
        );
    }

    public static LocalStructCReturn MoverSul(LocalStructCReturn loc, decimal valor)
    {
        return MoverNorte(loc, -valor);
    }

    public static LocalStructCReturn MoverLeste(LocalStructCReturn loc, decimal valor)
    {
        return new LocalStructCReturn(
            loc.Latitude,
            Program.AjustarLongitude(loc.Longitude + valor)
        );
    }

    public static LocalStructCReturn MoverOeste(LocalStructCReturn loc, decimal valor)
    {
        return MoverLeste(loc, -valor);
    }
}

public struct LocalStructSReturn
{
    public decimal Latitude;
    public decimal Longitude;

    public LocalStructSReturn(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    public static void MoverNorte(ref LocalStructSReturn loc, decimal valor)
    {
        loc.Latitude = Program.AjustarLatitude(loc.Latitude + valor);
    }

    public static void MoverSul(ref LocalStructSReturn loc, decimal valor)
    {
        MoverNorte(ref loc, -valor);
    }

    public static void MoverLeste(ref LocalStructSReturn loc, decimal valor)
    {
        loc.Longitude = Program.AjustarLongitude(loc.Longitude + valor);
    }

    public static void MoverOeste(ref LocalStructSReturn loc, decimal valor)
    {
        MoverLeste(ref loc, -valor);
    }
}