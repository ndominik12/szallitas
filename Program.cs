using System;

class Program
{
    static void Main()
    {
        int[] tomegek = { 16, 8, 9, 4, 3, 2, 4, 7, 7, 12, 3, 5, 4, 3, 2 };

        Console.WriteLine("2. feladat");

        int ossztomeg = 0;
        for (int i = 0; i < tomegek.Length; i++)
        {
            ossztomeg += tomegek[i];
        }

        Console.WriteLine("A tárgyak tömegének összege: " + ossztomeg + " kg");
    }
}