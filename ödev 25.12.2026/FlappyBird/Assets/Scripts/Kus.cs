using UnityEngine;

// Oyuncunun kontrol ettiği kuş (daire).
[RequireComponent(typeof(Rigidbody2D))]
public class Kus : MonoBehaviour
{
    [Tooltip("Zıplama anında verilen yukarı hız")]
    public float ziplamaHizi = 8.6f;

    [Tooltip("Kuşun yarıçapı (dünya birimi)")]
    public float yaricap = 0.54f;

    [Tooltip("Başlamadan önce yukarı aşağı süzülme miktarı")]
    public float suzulmeMiktari = 0.18f;

    Rigidbody2D rb;
    Camera kamera;
    float baslangicY;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        kamera = Camera.main;
        baslangicY = transform.position.y;
        rb.simulated = false; // oyun başlayana kadar fizik kapalı
    }

    void Update()
    {
        var oyun = OyunYoneticisi.Ornek;

        switch (oyun.Durum)
        {
            case OyunDurumu.Hazir:
                // Hafifçe süzül
                var p = transform.position;
                p.y = baslangicY + Mathf.Sin(Time.time * 3.3f) * suzulmeMiktari;
                transform.position = p;

                if (OyunYoneticisi.ZiplamaBasildi())
                {
                    oyun.OyunuBaslat();
                    rb.simulated = true;
                    Zipla();
                }
                break;

            case OyunDurumu.Oyunda:
                if (OyunYoneticisi.ZiplamaBasildi()) Zipla();
                EkranSinirlariniKontrolEt();
                break;

            case OyunDurumu.Bitti:
                // Yere kadar düş, sonra dur
                YerdeDur();
                break;
        }
    }

    void Zipla()
    {
        rb.linearVelocity = new Vector2(0f, ziplamaHizi);
    }

    float Ust => kamera.transform.position.y + kamera.orthographicSize;
    float Alt => kamera.transform.position.y - kamera.orthographicSize;

    void EkranSinirlariniKontrolEt()
    {
        var p = rb.position;

        // Tavana çarpınca dur (ölüm değil)
        if (p.y + yaricap > Ust)
        {
            rb.position = new Vector2(p.x, Ust - yaricap);
            if (rb.linearVelocity.y > 0f) rb.linearVelocity = Vector2.zero;
        }

        // Yere değince oyun biter
        if (p.y - yaricap <= Alt)
        {
            YerdeDur();
            OyunYoneticisi.Ornek.OyunBitti();
        }
    }

    void YerdeDur()
    {
        if (rb.position.y - yaricap <= Alt)
        {
            var yer = new Vector2(rb.position.x, Alt + yaricap);
            rb.position = yer;
            transform.position = yer; // fizik kapanınca görüntü de tam yere otursun
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (OyunYoneticisi.Ornek.Durum != OyunDurumu.Oyunda) return;

        if (diger.GetComponent<PuanBolgesi>() != null)
        {
            OyunYoneticisi.Ornek.PuanEkle();
        }
        else
        {
            // Boruya çarptı
            OyunYoneticisi.Ornek.OyunBitti();
        }
    }
}
