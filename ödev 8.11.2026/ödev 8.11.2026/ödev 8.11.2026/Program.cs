

// hocam 1 ile 50 arasında istiyorum çünkü benim yeni bilgisayarımın 32 gb rami var ona rağmen çok zorladı yüksek sayılar. optimizayonu sıkıntılı bir kod dikkatli olun hocam :d


using System;

class Program
{
    static void Main(string[] args)
    {
        int satirAdet;

        while (true)
        {
            Console.Write("Satır adeti girin (1-50): ");
            string giris = Console.ReadLine();

            if (!int.TryParse(giris, out satirAdet))
            {
                Console.WriteLine("Hata: Lütfen tam sayı giriniz.");
                continue;
            }

            if (satirAdet <= 0 || satirAdet > 50)
            {
                Console.WriteLine("Hata: 1 ile 50 arasında sayı giriniz.");
                continue;
            }

            break;
        }

        string deger1, deger2;

        while (true)
        {
            Console.Write("1. karakteri girin: ");
            deger1 = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(deger1) || deger1.Length != 1)
            {
                Console.WriteLine("Hata: Tek bir karakter giriniz.");
                continue;
            }

            break;
        }

        while (true)
        {
            Console.Write("2. karakteri girin: ");
            deger2 = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(deger2) || deger2.Length != 1)
            {
                Console.WriteLine("Hata: Tek bir karakter giriniz.");
                continue;
            }

            if (deger1 == deger2)
            {
                Console.WriteLine("Hata: Karakterler farklı olmalıdır.");
                continue;
            }

            break;
        }

        Console.WriteLine();
        Console.WriteLine("Oluşturulan şekil:");

        int satirNo = 1;

        for (int i = 1; i <= satirAdet * 2 - 1; i++)
        {
            int adet;

            if (i <= satirAdet)
                adet = i;
            else
                adet = satirAdet * 2 - i;

            string karakter;

            if (satirNo % 2 == 1)
                karakter = deger2;
            else
                karakter = deger1;

            for (int j = 0; j < adet; j++)
            {
                Console.Write(karakter + " ");
            }

            Console.WriteLine();
            satirNo++;
        }

        Console.WriteLine("Program tamamlandı.");
        Console.ReadLine();
    }
}
