
class ProsesData
{
    public T DapatkanNilaiTerbesar<T>(T nil1,T nil2,T nil3)
    {
        dynamic n1 = (dynamic) nil1;
        dynamic n2 = (dynamic) nil2;
        dynamic n3 = (dynamic) nil3
        dynamic largest = (dynamic) n1;

        if(n2 > largest)
            largest = n2;
        if(n3 > largest)
            largest = n3;
        return largest;


    }
}

public class Program
{
    public static void Main(string[] args)
    {
        ProsesData proses = new ProsesData();
        long terbesar = proses.DapatkanNilaiTerbesar(12, 34, 56);
        Console.WriteLine($"Nilai Terbesar: {terbesar}");
    }
}