using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    /// Gerakan kecil yang lembut: tidak ada kilatan, tidak ada guncangan layar.
    public static class Gerak
    {
        public static float Halus(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        public static float Pegas(float t) { t = Mathf.Clamp01(t) - 1; return 1 + t * t * (2.2f * t + 1.2f); }

        public static IEnumerator Nanti(float s, Action a) { yield return new WaitForSeconds(s); a(); }

        public static IEnumerator Nilai(float lama, Action<float> f)
        {
            for (float t = 0; t < 1; t += Time.deltaTime / lama) { f(t); yield return null; }
            f(1);
        }

        public static IEnumerator Muncul(Transform t, float tunda)
        {
            var k = t.localScale;
            t.localScale = Vector3.zero;
            yield return new WaitForSeconds(tunda);
            for (float s = 0; s < 1; s += Time.deltaTime / .38f) { if (t == null) yield break; t.localScale = k * Mathf.Max(.01f, Pegas(s)); yield return null; }
            if (t != null) t.localScale = k;
        }

        /// Lompat dengan memendek dan memanjang (titik tumpu di kaki).
        public static IEnumerator Lompat(Transform t, float tinggi, int kali)
        {
            Vector3 p = t.localPosition, k = t.localScale;
            for (int i = 0; i < kali; i++)
            {
                for (float s = 0; s < 1; s += Time.deltaTime / .42f)
                {
                    if (t == null) yield break;
                    float y = Mathf.Sin(s * Mathf.PI), r = s < .12f || s > .88f ? .9f : 1 + .07f * y;
                    t.localPosition = p + Vector3.up * y * tinggi / 100;
                    t.localScale = new Vector3(k.x * (2 - r), k.y * r, 1);
                    yield return null;
                }
            }
            if (t == null) yield break;
            t.localPosition = p; t.localScale = k;
        }

        public static IEnumerator Geleng(Transform t)
        {
            var p = t.localPosition;
            for (float s = 0; s < 1; s += Time.deltaTime / .45f)
            {
                if (t == null) yield break;
                t.localPosition = p + Vector3.right * Mathf.Sin(s * Mathf.PI * 4) * .1f * (1 - s);
                yield return null;
            }
            if (t != null) t.localPosition = p;
        }

        static readonly string[] warna = { "#FFB5A8", "#FFDD8C", "#A8DDB5", "#A9D7F5", "#CBC1F6" };

        /// Beberapa potongan kertas warna lembut.
        public static IEnumerator Kertas(Transform akar, float x, float y, int n)
        {
            var L = new List<Transform>(); var V = new List<Vector2>();
            for (int i = 0; i < n; i++)
            {
                var g = Gambar.Buat("potong", akar, x, y, 24, 950);
                g.GetComponent<SpriteRenderer>().color = Gambar.Warna(warna[i % warna.Length]);
                float a = UnityEngine.Random.Range(.15f, .85f) * Mathf.PI;
                L.Add(g.transform); V.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * UnityEngine.Random.Range(3f, 6f));
            }
            for (float t = 0; t < 1.3f; t += Time.deltaTime)
            {
                for (int i = 0; i < L.Count; i++)
                {
                    if (L[i] == null) yield break;
                    V[i] += Vector2.down * 9 * Time.deltaTime;
                    L[i].localPosition += (Vector3)V[i] * Time.deltaTime;
                    L[i].Rotate(0, 0, 140 * Time.deltaTime);
                    Gambar.Pudar(L[i], Mathf.Clamp01((1.3f - t) * 2));
                }
                yield return null;
            }
            foreach (var t in L) if (t != null) UnityEngine.Object.Destroy(t.gameObject);
        }
    }

    /// Bidang yang bisa diketuk. Ukurannya dalam piksel rancangan.
    public class Tombol : MonoBehaviour
    {
        static readonly List<Tombol> semua = new List<Tombol>();
        static Tombol ditekan;
        public Action Aksi;
        public bool Aktif = true;
        float w, h, ox, oy, k = 1, tuju = 1;
        Vector3 asal;
        bool adaAsal;

        public static Tombol Pasang(GameObject g, float w, float h, float ox, float oy, Action a)
        {
            var t = g.AddComponent<Tombol>();
            t.w = w / 100; t.h = h / 100; t.ox = ox / 100; t.oy = -oy / 100; t.Aksi = a;
            return t;
        }

        void OnEnable() { semua.Add(this); }
        void OnDisable() { semua.Remove(this); if (ditekan == this) ditekan = null; }

        public static void Tekan(Vector2 p)
        {
            ditekan = null;
            float dekat = float.MaxValue;
            foreach (var t in semua)
            {
                if (!t.Aktif) continue;
                Vector2 c = (Vector2)t.transform.position + new Vector2(t.ox, t.oy), d = p - c;
                if (Mathf.Abs(d.x) > t.w / 2 || Mathf.Abs(d.y) > t.h / 2 || d.sqrMagnitude >= dekat) continue;
                dekat = d.sqrMagnitude; ditekan = t;
            }
            if (ditekan == null) return;
            if (!ditekan.adaAsal || Mathf.Approximately(ditekan.k, 1)) { ditekan.asal = ditekan.transform.localScale; ditekan.adaAsal = true; }
            ditekan.tuju = .93f;
        }

        public static void Lepas(bool jadi)
        {
            var t = ditekan; ditekan = null;
            if (t == null) return;
            t.tuju = 1;
            if (jadi && t.Aktif && t.Aksi != null) { Suara.Ketuk(); t.Aksi(); }
        }

        void Update()
        {
            if (!adaAsal || Mathf.Approximately(k, tuju)) return;
            k = Mathf.MoveTowards(k, tuju, Time.deltaTime * 1.1f);
            transform.localScale = asal * k;
        }
    }
}
