using UnityEngine;

// Bir çift boruyu (üst + alt) sola doğru kaydırır.
public class Boru : MonoBehaviour
{
    [HideInInspector] public float hiz = 3.9f;
    [HideInInspector] public float silinmeX = -12f;

    void Update()
    {
        // Oyun bitince borular durur
        if (OyunYoneticisi.Ornek.Durum != OyunDurumu.Oyunda) return;

        transform.position += Vector3.left * hiz * Time.deltaTime;

        if (transform.position.x < silinmeX)
            Destroy(gameObject);
    }
}
