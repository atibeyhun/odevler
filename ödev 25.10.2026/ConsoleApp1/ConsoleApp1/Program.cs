using System;

class Program
{
    static void Main(string[] args)
    {
        Random rastgele = new Random();
        int[] sayilar = new int[10];

        int enBuyuk = 0;
        int enKucuk = 0;
        int enBuyukSira = 1;
        int enKucukSira = 1;
        int ciftAdet = 0;
        int tekAdet = 0;

        Console.WriteLine("Üretilen sayılar:");

        for (int i = 0; i < sayilar.Length; i++)
        {
            sayilar[i] = rastgele.Next(1, 101);
            Console.WriteLine((i + 1) + ". sayı: " + sayilar[i]);
        }

        enBuyuk = sayilar[0];
        enKucuk = sayilar[0];

        for (int i = 0; i < sayilar.Length; i++)
        {
            if (sayilar[i] > enBuyuk)
            {
                enBuyuk = sayilar[i];
                enBuyukSira = i + 1;
            }

            if (sayilar[i] < enKucuk)
            {
                enKucuk = sayilar[i];
                enKucukSira = i + 1;
            }

            if (sayilar[i] % 2 == 0)
            {
                ciftAdet++;
            }
            else
            {
                tekAdet++;
            }
        }

        Console.WriteLine();
        Console.WriteLine("En büyük sayı: " + enBuyuk);
        Console.WriteLine("En küçük sayı: " + enKucuk);

        Console.WriteLine("Çift sayı adeti: " + ciftAdet);
        Console.WriteLine("Tek sayı adeti: " + tekAdet);

        Console.WriteLine("En büyük sayı " + enBuyukSira + ". sırada");
        Console.WriteLine("En küçük sayı " + enKucukSira + ". sırada");

        Console.WriteLine();
        Console.Write("Bir sayı giriniz: ");
        int girilenSayi = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Girdiğiniz sayıdan büyük olan sayılar:");

        for (int i = 0; i < sayilar.Length; i++)
        {
            if (sayilar[i] > girilenSayi)
            {
                Console.WriteLine(sayilar[i]);
            }
        }

        Console.ReadLine();
    }
}