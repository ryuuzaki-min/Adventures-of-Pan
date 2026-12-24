using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    [Serializable] public class DataRumah { public string id, nama; public float x, y, pintuNaik, pintuLebar; public bool pintu, buka; }
    [Serializable] public class DataTitik { public float x, y; }
    [Serializable] public class DataPohon { public string g; public float x, y, s; }
    [Serializable] public class DataBunga { public float x, y; public int w; }
    [Serializable] public class DataDesa { public float lebar, tinggi; public DataRumah[] rumah; public DataTitik[] jalan; public DataPohon[] pohon; public DataBunga[] bunga; }

    /// Beranda: kampung yang digulir ke bawah. Ketuk rumah, lalu Panpan dan Akapan berjalan ke sana.
    public class Desa : Layar
    {
        static DataDesa D;
        static readonly string[] warnaBunga = { "#FFB5A8", "#FFFFFF", "#CBC1F6", "#FFDD8C", "#FFC4D8" };
        readonly string asal;
        readonly List<Transform> goyang = new List<Transform>(), awan = new List<Transform>();
        readonly Dictionary<string, Transform> pintu = new Dictionary<string, Transform>();
        Tokoh p, a;
        Transform pesan;
        TextMesh tulisUmur;
        float kamY, laju, waktu;
        bool berjalan;

        public Desa(string dari) { asal = dari; }

        public static int Umur { get { return PlayerPrefs.GetInt("umur", 2); } set { PlayerPrefs.SetInt("umur", value); PlayerPrefs.Save(); } }

        float X(float x) { return x - 540; }

        protected override void Susun()
        {
            if (D == null) D = JsonUtility.FromJson<DataDesa>(Resources.Load<TextAsset>("Data/kampung").text);
            UkuranBerubah();
            var l = Gambar.Buat("latar", akar, 0, D.tinggi, 2400, -2000);
            l.name = "Latar";
            foreach (var q in new[] { new Vector3(220, 330, 260), new Vector3(760, 420, 190), new Vector3(1250, 300, 230), new Vector3(-260, 400, 220) })
                awan.Add(Gambar.Buat("awan", akar, X(q.x), q.y, q.z, -1900).transform);
            Gambar.Buat("papan", akar, X(570), 560, 330, -1800);
            Gambar.Tulis(akar, "Kampung Bermain", X(570), 466, 34, -1799, Gambar.Tinta);
            foreach (var b in D.bunga) Gambar.Buat("bunga", akar, X(b.x), b.y, 58, (int)b.y - 400).GetComponent<SpriteRenderer>().color = Gambar.Warna(warnaBunga[b.w % 5]);
            foreach (var q in D.pohon)
            {
                var g = Gambar.Buat(q.g, akar, X(q.x), q.y, 0, (int)q.y);
                g.transform.localScale = new Vector3(q.s, q.s, 1);
                if (q.g != "semak") goyang.Add(g.transform);
            }
            foreach (var r in D.rumah) Rumah(r);
            var m = Cari(asal) ?? D.rumah[0];
            var s = D.jalan[Dekat(m.y + 96)];
            p = Tokoh.Buat("p", "pilot", akar, X(s.x) - 45, s.y - 10, 128, 0);
            a = Tokoh.Buat("a", "pilot", akar, X(s.x) + 50, s.y + 15, 128, 0);
            kamY = s.y - 250;
            var u = Gambar.Wadah("Umur", Kam.transform, 0, 0);
            Gambar.Buat("bulat", u.transform, 0, 0, 150, 1200);
            tulisUmur = Gambar.Tulis(u.transform, "", 0, -84, 40, 1201, Gambar.Tinta);
            tombolUmur = u.transform;
            Tombol.Pasang(u, 170, 170, 0, -75, () => { Umur = Umur == 2 ? 4 : 2; TulisUmur(); Pesan(Umur == 2 ? "Untuk umur 2 sampai 3 tahun" : "Untuk umur 4 tahun ke atas", null); });
            TulisUmur();
            Letak(0);
        }
        Transform tombolUmur;

        void TulisUmur() { tulisUmur.text = Umur == 2 ? "2–3" : "4+"; }

        DataRumah Cari(string id) { foreach (var r in D.rumah) if (r.id == id) return r; return null; }

        int Dekat(float y)
        {
            int k = 0;
            for (int i = 1; i < D.jalan.Length; i++) if (Mathf.Abs(D.jalan[i].y - y) < Mathf.Abs(D.jalan[k].y - y)) k = i;
            return k;
        }

        void Rumah(DataRumah r)
        {
            var g = Gambar.Wadah("Rumah-" + r.id, akar, X(r.x), r.y);
            Gambar.Buat("rumah-" + r.id, g.transform, 0, 26, 0, (int)r.y);
            if (r.pintu)
            {
                // Engsel di sisi kiri: pintu dibuka dengan mengecilkan lebarnya.
                var e = Gambar.Wadah("Engsel", g.transform, -r.pintuLebar / 2, -r.pintuNaik);
                Gambar.Buat("pintu-" + r.id, e.transform, r.pintuLebar / 2, 0, r.pintuLebar, (int)r.y + 1);
                pintu[r.id] = e.transform;
            }
            if (r.id == "suara") { Gambar.Buat("segera", g.transform, 0, -250, 200, (int)r.y + 2); Gambar.Tulis(g.transform, "Segera", 0, -286, 36, (int)r.y + 3, Gambar.Tinta); }
            Gambar.Label(g.transform, r.nama, 0, 68, 38, 800);
            Tombol.Pasang(g, 400, 480, 0, -150, () => Ketuk(r));
        }

        void Ketuk(DataRumah r)
        {
            if (berjalan) return;
            berjalan = true;
            Suara.Ucap(r.nama);
            Jalankan(Berjalan(r));
        }

        IEnumerator Berjalan(DataRumah r)
        {
            // Rute: jalan utama sampai cabang rumah, lalu ke depan pintu.
            Vector2 kini = new Vector2(p.transform.localPosition.x * 100 + 45, -p.transform.localPosition.y * 100 + 10);
            int i = Dekat(kini.y), j = Dekat(r.y + 96);
            var L = new List<Vector2> { kini };
            for (int k = i; k != j; k += j > i ? 1 : -1) L.Add(new Vector2(X(D.jalan[k].x), D.jalan[k].y));
            L.Add(new Vector2(X(D.jalan[j].x), r.y + 96));
            L.Add(new Vector2(X((r.x + 540) / 2), r.y + 84));
            L.Add(new Vector2(X(r.x), r.y + 34));
            float pj = 0;
            for (int k = 1; k < L.Count; k++) pj += Vector2.Distance(L[k - 1], L[k]);
            float lama = Mathf.Clamp(pj / 520, .5f, 2.6f), sebelum = kini.x;
            for (float t = 0; t < 1; t += Time.deltaTime / lama)
            {
                Vector2 q = Di(L, pj * Gerak.Halus(t)), q2 = Di(L, Mathf.Max(0, pj * Gerak.Halus(t) - 85));
                Taruh(p, q + new Vector2(-45, -10) * (1 - t), q.x - sebelum); Taruh(a, q2 + new Vector2(50, 15) * (1 - t), q.x - sebelum);
                sebelum = q.x; laju = 0;
                kamY = Mathf.Lerp(kamY, q.y - 200, 1 - Mathf.Exp(-5 * Time.deltaTime));
                yield return null;
            }
            p.Langkah(false, 0); a.Langkah(false, 0);
            if (!r.buka)
            {
                p.transform.localPosition += Vector3.left * .55f; a.transform.localPosition += Vector3.right * .2f;
                Pesan(r.id == "suara" ? "Panggung Suara segera dibuka!" : "Rumah ini masih dibangun, ya!", r);
                berjalan = false;
                yield break;
            }
            Suara.Betul();
            Transform e;
            pintu.TryGetValue(r.id, out e);
            float o0 = Kam.orthographicSize;
            Vector3 k0 = Kam.transform.position, k1 = new Vector3(X(r.x) / 100, -(r.y - 70) / 100, -10);
            tombolUmur.gameObject.SetActive(false);
            for (float t = 0; t < 1; t += Time.deltaTime / .9f)
            {
                if (e != null) e.localScale = new Vector3(Mathf.Lerp(1, .18f, Gerak.Halus(t * 2)), 1, 1);
                float m = Gerak.Halus(t * 2 - .6f), z = Gerak.Halus(t);
                Gambar.Pudar(p.transform, 1 - m); Gambar.Pudar(a.transform, 1 - m);
                zum = true;
                Kam.orthographicSize = Mathf.Lerp(o0, o0 * .42f, z);
                Kam.transform.position = Vector3.Lerp(k0, k1, z);
                yield return null;
            }
            Inti.I.Buka(() => new Dalam());
        }
        bool zum;

        static Vector2 Di(List<Vector2> L, float d)
        {
            for (int k = 1; k < L.Count; k++) { float s = Vector2.Distance(L[k - 1], L[k]); if (d <= s) return Vector2.Lerp(L[k - 1], L[k], s < .01f ? 1 : d / s); d -= s; }
            return L[L.Count - 1];
        }

        void Taruh(Tokoh t, Vector2 q, float dx)
        {
            t.transform.localPosition = new Vector3(q.x / 100, -q.y / 100, 0);
            t.Urutan = (int)q.y + 5;
            t.Langkah(true, dx);
        }

        void Pesan(string s, DataRumah r)
        {
            if (pesan != null) UnityEngine.Object.Destroy(pesan.gameObject);
            Suara.Ucap(s);
            var g = Gambar.Wadah("Pesan", akar, 0, r == null ? kamY - 60 : r.y - 440);
            pesan = g.transform;
            Gambar.Label(pesan, s, 0, 0, 44, 1300);
            Jalankan(Gerak.Muncul(pesan, 0));
            var ini = g;
            Nanti(2.6f, () => { if (ini != null) UnityEngine.Object.Destroy(ini); });
        }

        public override void Siap() { Suara.Ucap(asal == null ? "Selamat datang di Kampung Bermain! Mau ke rumah mana?" : "Mau ke rumah mana lagi?"); }

        public override void UkuranBerubah()
        {
            // HP dan tab berdiri: selebar kampung. Mendatar: dilihat lebih dekat.
            Kam.orthographicSize = Inti.I.Lebar ? 5.8f : Mathf.Max(5.4f / Kam.aspect, 7.2f);
        }

        void Letak(float dt)
        {
            float s = Kam.orthographicSize * 100;
            kamY = Mathf.Clamp(kamY, s, Mathf.Max(s, D.tinggi - s));
            Kam.transform.position = new Vector3(0, -kamY / 100, -10);
            float w = Mathf.Min(s * Kam.aspect, 620);
            tombolUmur.localPosition = new Vector3((w - 105) / 100, (s - 190) / 100, 10);
        }

        public override void Seret(Vector2 d, float dt) { if (berjalan) return; kamY += d.y * 100; laju = dt > 0 ? Mathf.Lerp(laju, d.y * 100 / dt, .4f) : 0; }

        public override void Perbarui(float dt)
        {
            Suara.Perbarui();
            waktu += dt;
            if (!Input.GetMouseButton(0) && Mathf.Abs(laju) > 5) { kamY += laju * dt; laju *= Mathf.Exp(-4 * dt); }
            if (!zum && tombolUmur != null) Letak(dt);
            for (int i = 0; i < goyang.Count; i++) goyang[i].localRotation = Quaternion.Euler(0, 0, Mathf.Sin(waktu * .9f + i * 1.3f) * 1.3f);
            for (int i = 0; i < awan.Count; i++)
            {
                var q = awan[i].localPosition; q.x += (.1f + i * .03f) * dt; if (q.x > 13) q.x = -13; awan[i].localPosition = q;
            }
        }

        public override void Kembali() { Application.Quit(); }

        public override void Tutup() { if (tombolUmur != null) UnityEngine.Object.Destroy(tombolUmur.gameObject); base.Tutup(); }
    }
}
