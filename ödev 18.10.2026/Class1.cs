Console.Write("Büyük sayı girin: "); //hocam tam olarak istediğiniz akışta yazdım, örnek terminal çıkışı yazmışsınız tam yapmak istedim ve ben kodlara yorum yazmayı çok severim, tek whileda yazabilirsiniz dediniz ama affınıza sığınıyorum çünkü anlık olarak oyun geliştiriyorum hızlıca bitirmek istedim :)
int buyuk = Convert.ToInt32(Console.ReadLine());

Console.Write("Küçük sayı girin: ");
int kucuk = Convert.ToInt32(Console.ReadLine());

while (kucuk < 1 || kucuk > 10 || kucuk >= buyuk) //Hata tespiti için gerekli while döngüsü burda hocam. basit koşul görebildiğiniz gibi.
{
    Console.WriteLine("HATA! - Küçük sayı büyük sayıdan küçük olmalı ve 1 ile 10 arasında olmalıdır.");

    Console.Write("Küçük sayı girin: ");
    kucuk = Convert.ToInt32(Console.ReadLine());
}

int sayi = kucuk;

while (sayi <= buyuk)// += kullanarak katlarını basit bir şekilde böyle yazdırabiliriz. okuduğunuz için teşekkürler hocam
{
    Console.WriteLine(sayi);
    sayi += kucuk;
}