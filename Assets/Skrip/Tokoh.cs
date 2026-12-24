using System.Collections;
using UnityEngine;

namespace Kampung
{
    /// Panpan (p) atau Akapan (a): berdiri bernapas, berjalan berayun, dan bersorak.
    public class Tokoh : MonoBehaviour
    {
        SpriteRenderer r;
        Transform badan;
        Sprite diam, jalan;
        float fase, skala, arah = 1;
        bool melangkah;

        public static Tokoh Buat(string kode, string baju, Transform induk, float x, float y, float tinggi, int urutan)
        {
            var g = Gambar.Wadah("Tokoh-" + kode, induk, x, y);
            var t = g.AddComponent<Tokoh>();
            var b = Gambar.Buat(kode + "-" + baju + "-depan", g.transform, 0, 0, 0, urutan);
            t.badan = b.transform;
            t.r = b.GetComponent<SpriteRenderer>();
            t.diam = t.r.sprite;
            t.jalan = baju == "pilot" ? Gambar.Ambil(kode + "-pilot-jalan") : t.diam;
            t.skala = tinggi / 100 / t.diam.bounds.size.y;
            t.fase = kode == "a" ? 1.7f : 0;
            t.badan.localScale = new Vector3(t.skala, t.skala, 1);
            return t;
        }

        public void Langkah(bool ya, float dx)
        {
            if (Mathf.Abs(dx) > .002f) arah = dx < 0 ? -1 : 1;
            if (ya != melangkah) { melangkah = ya; r.sprite = ya ? jalan : diam; }
        }

        public int Urutan { set { r.sortingOrder = value; } }

        void Update()
        {
            fase += Time.deltaTime;
            if (melangkah)
            {
                float s = Mathf.Sin(fase * 11);
                badan.localPosition = Vector3.up * Mathf.Abs(s) * .07f;
                badan.localRotation = Quaternion.Euler(0, 0, s * 4);
                badan.localScale = new Vector3(skala * arah, skala, 1);
            }
            else
            {
                float n = Mathf.Sin(fase * 2.1f) * .012f;
                badan.localPosition = Vector3.zero;
                badan.localRotation = Quaternion.identity;
                badan.localScale = new Vector3(skala * (1 - n), skala * (1 + n), 1);
            }
        }

        public IEnumerator Sorak(int kali) { return Gerak.Lompat(transform, 60, kali); }
    }
}
