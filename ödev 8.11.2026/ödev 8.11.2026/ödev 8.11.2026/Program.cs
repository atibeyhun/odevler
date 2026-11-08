using System;

class Program
{
    static void Main(string[] args)
    {
        int satirAdet;

        while (true)
        {
            Console.Write("Satır adeti girin: ");

            if (int.TryParse(Console.ReadLine(), out satirAdet) && satirAdet > 0)
                break;

            Console.WriteLine("Hatalı giriş yaptınız. Lütfen pozitif bir sayı girin.");
        }

        string deger1, deger2;

        do
        {
            Console.Write("Yazdırmak istediğiniz 1. karakteri girin: ");
            deger1 = Console.ReadLine();
        }
        while (string.IsNullOrEmpty(deger1));

        do
        {
            Console.Write("Yazdırmak istediğiniz 2. karakteri girin: ");
            deger2 = Console.ReadLine();
        }
        while (string.IsNullOrEmpty(deger2));

        for (int i = 1; i <= satirAdet * 2 - 1; i++)
        {
            int adet;

            if (i <= satirAdet)
                adet = i;
            else
                adet = satirAdet * 2 - i;

            for (int j = 0; j < adet; j++)
            {
                Console.Write(deger1 + " ");
            }

            Console.WriteLine();

            for (int j = 0; j < adet; j++)
            {
                Console.Write(deger2 + " ");
            }

            Console.WriteLine();
        }
    }
}