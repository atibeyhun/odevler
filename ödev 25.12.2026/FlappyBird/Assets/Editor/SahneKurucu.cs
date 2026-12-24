using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Oyun sahnesini ve boru prefabını otomatik olarak kurar.
// Menü: Flappy Bird > Sahneyi Kur
public static class SahneKurucu
{
    // Unity'nin hazır 2D spriteları (Create > 2D > Sprites menüsündekiler)
    const string HazirSpriteKlasoru = "Packages/com.unity.2d.sprite/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/";

    const string SahneYolu = "Assets/Scenes/Oyun.unity";
    const string PrefabYolu = "Assets/Prefabs/Boru.prefab";

    // Ölçüler (dünya birimi)
    const float KusX = -3.2f;
    const float KusYaricap = 0.54f;
    const float Cizgi = 0.055f;      // siyah kenar kalınlığı
    const float BoruGenislik = 1.25f;
    const float BoruBosluk = 3.2f;
    const float BoruUzunluk = 12f;

    static readonly Color Siyah = Color.black;
    static readonly Color Beyaz = Color.white;

    [MenuItem("Flappy Bird/Sahneyi Kur")]
    public static void Kur()
    {
        Sprite daire = HazirSpriteAl("Circle");
        Sprite kare = HazirSpriteAl("Square");

        var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---- Kamera ----
        var kameraGO = new GameObject("Main Camera");
        kameraGO.tag = "MainCamera";
        var kamera = kameraGO.AddComponent<Camera>();
        kamera.orthographic = true;
        kamera.orthographicSize = 5f;
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Beyaz;
        kameraGO.transform.position = new Vector3(0f, 0f, -10f);

        // ---- Boru prefabı ----
        Boru boruPrefabi = BoruPrefabiOlustur(kare);

        // ---- Kuş ----
        var kusGO = new GameObject("Kus");
        kusGO.transform.position = new Vector3(KusX, 0f, 0f);
        CerceveliSekil(kusGO.transform, daire, KusYaricap * 2f, KusYaricap * 2f, 10);
        var rb = kusGO.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2.73f;                       // ≈ 26.8 birim/sn²
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        var cc = kusGO.AddComponent<CircleCollider2D>();
        cc.radius = KusYaricap;
        var kus = kusGO.AddComponent<Kus>();
        kus.yaricap = KusYaricap;

        // ---- Boru oluşturucu ----
        var olusturucuGO = new GameObject("BoruOlusturucu");
        var olusturucu = olusturucuGO.AddComponent<BoruOlusturucu>();
        olusturucu.boruPrefabi = boruPrefabi;
        olusturucu.bosluk = BoruBosluk;

        // ---- Arayüz ----
        var yonetici = new GameObject("OyunYoneticisi").AddComponent<OyunYoneticisi>();
        ArayuzKur(yonetici);

        // ---- Kaydet ----
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(sahne, SahneYolu);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SahneYolu, true) };
        PlayerSettings.productName = "Flappy Bird";
        AssetDatabase.SaveAssets();

        Debug.Log("Flappy Bird sahnesi kuruldu: " + SahneYolu);
    }

    // Hazır spriteı Assets/Sprites klasörüne kopyalar ve yükler.
    static Sprite HazirSpriteAl(string ad)
    {
        string hedef = "Assets/Sprites/" + ad + ".png";
        if (!File.Exists(hedef))
        {
            Directory.CreateDirectory("Assets/Sprites");
            if (!AssetDatabase.CopyAsset(HazirSpriteKlasoru + ad + ".png", hedef))
                throw new System.Exception("Hazır sprite kopyalanamadı: " + ad + " (2D Sprite paketi yüklü mü?)");
        }

        var ice = (TextureImporter)AssetImporter.GetAtPath(hedef);
        ice.textureType = TextureImporterType.Sprite;
        ice.spriteImportMode = SpriteImportMode.Single;
        ice.spritePixelsPerUnit = 256f;               // 256 px = 1 birim
        ice.spritePivot = new Vector2(0.5f, 0.5f);
        ice.SaveAndReimport();

        return AssetDatabase.LoadAllAssetsAtPath(hedef).OfType<Sprite>().First();
    }

    // Siyah dış şekil + içinde biraz küçük beyaz şekil = çizimdeki gibi içi boş görünüm
    static void CerceveliSekil(Transform ebeveyn, Sprite sprite, float genislik, float yukseklik, int sira)
    {
        var kenar = new GameObject("Kenar");
        kenar.transform.SetParent(ebeveyn, false);
        kenar.transform.localScale = new Vector3(genislik, yukseklik, 1f);
        var sr = kenar.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Siyah;
        sr.sortingOrder = sira;

        var ic = new GameObject("Ic");
        ic.transform.SetParent(ebeveyn, false);
        ic.transform.localScale = new Vector3(genislik - 2f * Cizgi, yukseklik - 2f * Cizgi, 1f);
        var sr2 = ic.AddComponent<SpriteRenderer>();
        sr2.sprite = sprite;
        sr2.color = Beyaz;
        sr2.sortingOrder = sira + 1;
    }

    static Boru BoruPrefabiOlustur(Sprite kare)
    {
        var kok = new GameObject("Boru");
        kok.AddComponent<Boru>();
        var rb = kok.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        float merkezeUzaklik = BoruBosluk / 2f + BoruUzunluk / 2f;
        TekBoru(kok.transform, "UstBoru", merkezeUzaklik, kare);
        TekBoru(kok.transform, "AltBoru", -merkezeUzaklik, kare);

        // Kuş borunun arkasına tamamen geçince puan verilir
        var puan = new GameObject("PuanBolgesi");
        puan.transform.SetParent(kok.transform, false);
        puan.transform.localPosition = new Vector3(BoruGenislik / 2f + KusYaricap * 2f, 0f, 0f);
        var bc = puan.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.1f, BoruBosluk);
        puan.AddComponent<PuanBolgesi>();

        Directory.CreateDirectory("Assets/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAsset(kok, PrefabYolu);
        Object.DestroyImmediate(kok);
        return prefab.GetComponent<Boru>();
    }

    static void TekBoru(Transform ebeveyn, string ad, float y, Sprite kare)
    {
        var go = new GameObject(ad);
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = new Vector3(0f, y, 0f);
        CerceveliSekil(go.transform, kare, BoruGenislik, BoruUzunluk, 0);
        var bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(BoruGenislik, BoruUzunluk);
    }

    // ---------------- Arayüz ----------------

    static void ArayuzKur(OyunYoneticisi yonetici)
    {
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var olcek = canvasGO.AddComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1920, 1080);
        olcek.matchWidthOrHeight = 0.5f;

        var kok = canvasGO.transform;

        // Puan (üst orta)
        yonetici.puanYazisi = Yazi(kok, "Puan", "0", 90, new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(400, 120), TextAnchor.MiddleCenter);

        // En yüksek puan (sağ üst)
        yonetici.enYuksekYazisi = Yazi(kok, "EnYuksek", "En Yüksek: 0", 38, new Vector2(1f, 1f), new Vector2(-230, -45), new Vector2(420, 60), TextAnchor.MiddleRight);

        // Başlangıç paneli
        var baslangic = Panel(kok, "BaslangicPaneli", false);
        Yazi(baslangic.transform, "Baslik", "FLAPPY BIRD", 110, new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(1200, 150), TextAnchor.MiddleCenter);
        Yazi(baslangic.transform, "Bilgi", "Başlamak için Boşluk tuşuna bas veya tıkla", 46, new Vector2(0.5f, 0.5f), new Vector2(0, -190), new Vector2(1400, 80), TextAnchor.MiddleCenter);
        yonetici.baslangicPaneli = baslangic;

        // Oyun bitti paneli (beyaz kutu, siyah kenar)
        var bitis = Panel(kok, "BitisPaneli", true);
        var rt = (RectTransform)bitis.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(720, 400);
        rt.anchoredPosition = Vector2.zero;
        Yazi(bitis.transform, "Baslik", "OYUN BİTTİ", 76, new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(700, 100), TextAnchor.MiddleCenter);
        yonetici.bitisPuanYazisi = Yazi(bitis.transform, "Puan", "Puan: 0", 50, new Vector2(0.5f, 1f), new Vector2(0, -175), new Vector2(700, 70), TextAnchor.MiddleCenter);
        yonetici.bitisEnYuksekYazisi = Yazi(bitis.transform, "EnYuksek", "En Yüksek: 0", 50, new Vector2(0.5f, 1f), new Vector2(0, -245), new Vector2(700, 70), TextAnchor.MiddleCenter);
        var tekrar = Yazi(bitis.transform, "Tekrar", "Tekrar oynamak için Boşluk / tıkla", 34, new Vector2(0.5f, 1f), new Vector2(0, -330), new Vector2(700, 60), TextAnchor.MiddleCenter);
        tekrar.fontStyle = FontStyle.Normal;
        bitis.SetActive(false);
        yonetici.bitisPaneli = bitis;
    }

    static GameObject Panel(Transform ebeveyn, string ad, bool kutu)
    {
        var go = new GameObject(ad, typeof(RectTransform));
        go.transform.SetParent(ebeveyn, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        if (kutu)
        {
            var img = go.AddComponent<Image>();
            img.color = Beyaz;
            var kenar = go.AddComponent<Outline>();
            kenar.effectColor = Siyah;
            kenar.effectDistance = new Vector2(5, -5);
        }
        return go;
    }

    static Text Yazi(Transform ebeveyn, string ad, string metin, int boyut, Vector2 capa, Vector2 konum, Vector2 boyutlar, TextAnchor hizalama)
    {
        var go = new GameObject(ad, typeof(RectTransform));
        go.transform.SetParent(ebeveyn, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = capa;
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyutlar;

        var t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = metin;
        t.fontSize = boyut;
        t.fontStyle = FontStyle.Bold;
        t.color = Siyah;
        t.alignment = hizalama;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}
