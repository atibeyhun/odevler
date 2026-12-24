using UnityEngine;

// Ekranın sağından belirli aralıklarla yeni borular oluşturur.
public class BoruOlusturucu : MonoBehaviour
{
    public Boru boruPrefabi;

    [Tooltip("Boruların sola kayma hızı (birim/saniye)")]
    public float boruHizi = 3.9f;

    [Tooltip("Ardışık borular arasındaki yatay mesafe")]
    public float boruAraligi = 5.7f;

    [Tooltip("İki boru arasındaki açıklık (prefab ile aynı olmalı)")]
    public float bosluk = 3.2f;

    [Tooltip("Açıklığın ekranın üst/alt kenarına en az uzaklığı")]
    public float kenarPayi = 1.07f;

    Camera kamera;
    Boru sonBoru;

    void Start()
    {
        kamera = Camera.main;
    }

    float YarimGenislik => kamera.orthographicSize * kamera.aspect;

    void Update()
    {
        if (OyunYoneticisi.Ornek.Durum != OyunDurumu.Oyunda) return;

        float sagKenar = kamera.transform.position.x + YarimGenislik;

        if (sonBoru == null)
        {
            // İlk boru ekranın biraz dışında başlasın
            BoruOlustur(sagKenar + 1f);
        }
        else if (sonBoru.transform.position.x < sagKenar + 1f - boruAraligi)
        {
            BoruOlustur(sonBoru.transform.position.x + boruAraligi);
        }
    }

    void BoruOlustur(float x)
    {
        float yarim = kamera.orthographicSize - kenarPayi - bosluk / 2f;
        float y = kamera.transform.position.y + Random.Range(-yarim, yarim);

        sonBoru = Instantiate(boruPrefabi, new Vector3(x, y, 0f), Quaternion.identity, transform);
        sonBoru.hiz = boruHizi;
        sonBoru.silinmeX = kamera.transform.position.x - YarimGenislik - 2f;
    }
}
