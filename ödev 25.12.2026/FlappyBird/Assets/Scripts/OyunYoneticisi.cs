using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public enum OyunDurumu { Hazir, Oyunda, Bitti }

// Oyunun durumunu, puanı ve arayüzü yönetir.
public class OyunYoneticisi : MonoBehaviour
{
    public static OyunYoneticisi Ornek { get; private set; }

    [Header("Arayüz")]
    public Text puanYazisi;
    public Text enYuksekYazisi;
    public GameObject baslangicPaneli;
    public GameObject bitisPaneli;
    public Text bitisPuanYazisi;
    public Text bitisEnYuksekYazisi;

    [Header("Ayarlar")]
    [Tooltip("Oyun bittikten sonra yeniden başlatmak için beklenecek süre (saniye)")]
    public float yenidenBaslamaBeklemesi = 0.5f;

    public OyunDurumu Durum { get; private set; } = OyunDurumu.Hazir;
    public int Puan { get; private set; }

    const string EnYuksekAnahtari = "FlappyEnYuksek";
    int enYuksek;
    float bitisZamani;

    void Awake()
    {
        Ornek = this;
        enYuksek = PlayerPrefs.GetInt(EnYuksekAnahtari, 0);
    }

    void Start()
    {
        ArayuzuGuncelle();
    }

    void Update()
    {
        if (!ZiplamaBasildi()) return;

        if (Durum == OyunDurumu.Bitti && Time.time - bitisZamani > yenidenBaslamaBeklemesi)
        {
            // Sahneyi yeniden yükleyerek oyunu sıfırla
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void OyunuBaslat()
    {
        if (Durum != OyunDurumu.Hazir) return;
        Durum = OyunDurumu.Oyunda;
        ArayuzuGuncelle();
    }

    public void PuanEkle()
    {
        if (Durum != OyunDurumu.Oyunda) return;
        Puan++;
        ArayuzuGuncelle();
    }

    public void OyunBitti()
    {
        if (Durum != OyunDurumu.Oyunda) return;
        Durum = OyunDurumu.Bitti;
        bitisZamani = Time.time;

        if (Puan > enYuksek)
        {
            enYuksek = Puan;
            PlayerPrefs.SetInt(EnYuksekAnahtari, enYuksek);
            PlayerPrefs.Save();
        }
        ArayuzuGuncelle();
    }

    void ArayuzuGuncelle()
    {
        puanYazisi.text = Puan.ToString();
        puanYazisi.gameObject.SetActive(Durum != OyunDurumu.Hazir);
        enYuksekYazisi.text = "En Yüksek: " + enYuksek;
        baslangicPaneli.SetActive(Durum == OyunDurumu.Hazir);
        bitisPaneli.SetActive(Durum == OyunDurumu.Bitti);
        bitisPuanYazisi.text = "Puan: " + Puan;
        bitisEnYuksekYazisi.text = "En Yüksek: " + enYuksek;
    }

    // Boşluk, Yukarı Ok, W, fare tıklaması veya dokunma
    public static bool ZiplamaBasildi()
    {
#if ENABLE_INPUT_SYSTEM
        var klavye = Keyboard.current;
        var fare = Mouse.current;
        var dokunmatik = Touchscreen.current;
        return (klavye != null && (klavye.spaceKey.wasPressedThisFrame ||
                                   klavye.upArrowKey.wasPressedThisFrame ||
                                   klavye.wKey.wasPressedThisFrame))
            || (fare != null && fare.leftButton.wasPressedThisFrame)
            || (dokunmatik != null && dokunmatik.primaryTouch.press.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) ||
               Input.GetKeyDown(KeyCode.W) || Input.GetMouseButtonDown(0);
#endif
    }
}
