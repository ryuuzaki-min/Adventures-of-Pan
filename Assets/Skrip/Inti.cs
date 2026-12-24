using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    /// Titik awal permainan. Semua benda dibuat lewat kode, jadi adegannya sendiri kosong.
    public class Inti : MonoBehaviour
    {
        public static Inti I;
        public Camera Kam;
        public bool Lebar { get { return Kam.aspect > 1.05f; } }
        public Layar Kini;
        SpriteRenderer tirai;
        Vector2 tekanAwal, tekanAkhir;
        bool ditekan, diseret, sibuk;
        float aspek;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Mulai()
        {
            if (I != null) return;
            var g = new GameObject("Inti");
            DontDestroyOnLoad(g);
            I = g.AddComponent<Inti>();
        }

        void Awake()
        {
            I = this;
            Application.targetFrameRate = 60;
            var k = new GameObject("Kamera");
            k.transform.SetParent(transform);
            Kam = k.AddComponent<Camera>();
            Kam.orthographic = true;
            Kam.clearFlags = CameraClearFlags.SolidColor;
            Kam.backgroundColor = Gambar.Warna("#CDEBFA");
            k.AddComponent<AudioListener>();
            Suara.Siapkan(gameObject);
            tirai = Gambar.Buat("putih", k.transform, 0, 0, 0, 5000).GetComponent<SpriteRenderer>();
            tirai.transform.localPosition = new Vector3(0, -40, 5);
            tirai.transform.localScale = new Vector3(1000, 1000, 1);
            tirai.color = Gambar.Warna("#FFF6E4");
            aspek = Kam.aspect;
            StartCoroutine(Pindah(() => new Desa(null), true));
        }

        /// Pindah layar: tirai krem menutup pelan, layar diganti, lalu membuka lagi.
        public void Buka(Func<Layar> f) { if (!sibuk) StartCoroutine(Pindah(f, false)); }

        IEnumerator Pindah(Func<Layar> f, bool pertama)
        {
            sibuk = true;
            var w = tirai.color;
            if (!pertama)
                for (float t = 0; t < 1; t += Time.deltaTime / .28f) { w.a = Gerak.Halus(t); tirai.color = w; yield return null; }
            w.a = 1; tirai.color = w;
            if (Kini != null) Kini.Tutup();
            Kini = f();
            Kini.Bangun();
            yield return null;
            for (float t = 0; t < 1; t += Time.deltaTime / .35f) { w.a = 1 - Gerak.Halus(t); tirai.color = w; yield return null; }
            w.a = 0; tirai.color = w;
            sibuk = false;
            Kini.Siap();
        }

        public Vector2 Dunia(Vector3 p) { p.z = 10; return Kam.ScreenToWorldPoint(p); }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f);
            if (Kini == null) return;
            // Layar diputar atau jendela berubah: susun ulang layar yang sedang tampil.
            if (Mathf.Abs(Kam.aspect - aspek) > .01f) { aspek = Kam.aspect; Kini.UkuranBerubah(); }
            Kini.Perbarui(dt);
            if (sibuk) { ditekan = false; return; }
            if (Input.GetKeyDown(KeyCode.Escape)) { Kini.Kembali(); return; }
            Vector2 p = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) { ditekan = true; diseret = false; tekanAwal = tekanAkhir = p; Tombol.Tekan(Dunia(p)); }
            else if (ditekan && Input.GetMouseButton(0))
            {
                float satuan = Kam.orthographicSize * 2 / Mathf.Max(1, Screen.height);
                if (!diseret && (p - tekanAwal).magnitude * satuan > .35f) { diseret = true; Tombol.Lepas(false); }
                if (diseret) Kini.Seret((p - tekanAkhir) * satuan, dt);
                tekanAkhir = p;
            }
            else if (ditekan) { ditekan = false; if (diseret) Kini.SeretSelesai(); else Tombol.Lepas(true); }
        }
    }

    /// Satu layar penuh: kampung, isi rumah, permainan, atau hasil.
    public abstract class Layar
    {
        protected Transform akar;
        readonly List<Coroutine> kor = new List<Coroutine>();
        protected Camera Kam { get { return Inti.I.Kam; } }

        public virtual void Bangun() { akar = new GameObject(GetType().Name).transform; Susun(); }
        protected abstract void Susun();
        public virtual void Siap() { }
        public virtual void Perbarui(float dt) { }
        public virtual void Seret(Vector2 d, float dt) { }
        public virtual void SeretSelesai() { }
        public virtual void Kembali() { }
        public virtual void UkuranBerubah() { }

        protected Coroutine Jalankan(IEnumerator e) { var c = Inti.I.StartCoroutine(e); kor.Add(c); return c; }
        protected void Nanti(float s, Action a) { Jalankan(Gerak.Nanti(s, a)); }

        public virtual void Tutup()
        {
            foreach (var c in kor) if (c != null) Inti.I.StopCoroutine(c);
            kor.Clear();
            if (akar != null) UnityEngine.Object.Destroy(akar.gameObject);
            akar = null;
        }

        /// Layar tetap (bukan yang bisa digulir): seluruh bidang rancangan selalu terlihat.
        protected void KameraTetap(float lebarPx, float tinggiPx)
        {
            Kam.orthographicSize = Mathf.Max(tinggiPx / 200f, lebarPx / 200f / Kam.aspect);
            Kam.transform.position = new Vector3(0, 0, -10);
        }

        protected void Latar(string n)
        {
            var g = Gambar.Buat(n, akar, 0, 0, 0, -1000);
            var s = g.GetComponent<SpriteRenderer>().sprite.bounds.size;
            float t = Kam.orthographicSize * 2, l = t * Kam.aspect, k = Mathf.Max(t / s.y, l / s.x) * 1.02f;
            g.transform.localScale = new Vector3(k, k, 1);
            g.transform.localPosition = new Vector3(0, -s.y * k / 2, 0);
        }

        protected float Atas { get { return -Kam.orthographicSize * 100; } }
        protected float Kiri { get { return -Kam.orthographicSize * Kam.aspect * 100; } }

        /// Tombol kembali, judul, dan tombol ulang suara di bagian atas.
        protected void Bilah(string judul, Action ulangSuara)
        {
            float y = Atas + 120, x = Mathf.Max(Kiri + 95, -860);
            TombolBulat("panah", x, y, Kembali);
            if (ulangSuara != null) TombolBulat("ikon-suara", -x, y, ulangSuara);
            Gambar.Label(akar, judul, 0, y, 48, 900);
        }

        protected Tombol TombolBulat(string ikon, float x, float y, Action a)
        {
            var g = Gambar.Wadah("Tombol", akar, x, y + 60);
            Gambar.Buat("bulat", g.transform, 0, 0, 124, 900);
            Gambar.Buat(ikon, g.transform, 0, -12, 92, 901);
            return Tombol.Pasang(g, 150, 150, 0, -60, a);
        }
    }
}
