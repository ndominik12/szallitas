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

        Console.WriteLine("3. feladat");

        int[] dobozok = new int[tomegek.Length];
        int dobozIndex = 0;
        int aktualis = 0;

        for (int i = 0; i < tomegek.Length; i++)
        {
            if (aktualis + tomegek[i] <= 20)
            {
                aktualis += tomegek[i];
            }
            else
            {
                dobozok[dobozIndex] = aktualis;
                dobozIndex++;
                aktualis = tomegek[i];
            }
        }

        dobozok[dobozIndex] = aktualis;
        dobozIndex++;

        Console.Write("A dobozok tartalmának tömege (kg): ");
        for (int i = 0; i < dobozIndex; i++)
        {
            Console.Write(dobozok[i] + " ");
        }

        Console.WriteLine();
        Console.WriteLine("A szükséges dobozok száma: " + dobozIndex);
    }
}