internal class Program
{
    private static void Main(string[] args)
    {

        Vector3 v1 = new Vector3(1,2,3);
        Vector3 v2 = new Vector3(4,5,6);

        var toplam = v1+v2;
        var fark = v1-v2;
        var skaler = v1*2;

        var dot = v1.Dot(v2);
        var cross = v1.Cross(v2);


   Console.WriteLine("Toplam: " + toplam);
        Console.WriteLine("Fark: " + fark);
        Console.WriteLine("Skaler Çarpım: " + skaler);
        Console.WriteLine("Dot Product: " + dot);
        Console.WriteLine("Cross Product: " + cross);
        Console.WriteLine("Uzunluk v1: " + v1.Magnitude());
        Console.WriteLine("Normalize v1: " + v1.Normalize());

        Console.ReadLine();
    }
}