using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    /// Kerangka permainan pilih gambar: lima soal, tidak ada kalah.
    public class Kuis : Layar
    {
        const int N = 5;
        readonly Isi.Permainan m;
        readonly List<Soal> soal = new List<Soal>();
        readonly bool kecil = Desa.Umur == 2;
        int ke, pertama, coba;
        bool kunci, selesai;
        Transform papan;
        TextMesh tanya;
        Tokoh p;

        public Kuis(Isi.Permainan m)
        {
            this.m = m;
            var ada = new HashSet<string>();
            for (int i = 0; i < 400 && soal.Count < N; i++) { var s = m.Buat(kecil); if (ada.Add(s.Kunci)) soal.Add(s); }
            while (soal.Count < N) soal.Add(m.Buat(kecil));
        }

        bool W { get { return Inti.I.Lebar; } }

        protected override void Susun()
        {
            KameraTetap(W ? 1800 : 1080, W ? 1080 : 1960);
            Latar("latar-main");
            if (selesai) { Hasil(); return; }
            Bilah(m.Nama, Ucap);
            for (int i = 0; i < N; i++) Gambar.Buat(i < ke ? "titik-isi" : "titik", akar, (i - 2) * 70, Atas + (W ? 205 : 245), 46, 900).name = "Titik" + i;
            float gx = W ? 90 : 100, gy = Atas + (W ? 440 : 570);
            Gambar.Buat("gelembung", akar, gx, gy, W ? 900 : 780, 20);
            tanya = Gambar.Tulis(akar, "", gx, gy - (W ? 188 : 164), 64, 21, Gambar.Tinta);
            p = Tokoh.Buat("p", "pilot", akar, W ? -500 : -400, gy + 100, W ? 300 : 340, 25);
            Tanya();
        }

        void Ucap() { if (ke < N) Suara.Ucap(soal[ke].Ucap); }

        void Tanya()
        {
            if (papan != null) Object.Destroy(papan.gameObject);
            papan = Gambar.Wadah("Papan", akar, 0, 0).transform;
            var s = soal[ke];
            tanya.text = s.Tanya.IndexOf('\n') >= 0 ? s.Tanya : Gambar.Pecah(s.Tanya, 22);
            coba = 0; kunci = false;
            int n = s.Pilih.Length;
            for (int i = 0; i < n; i++)
            {
                float lb = W ? (n == 2 ? 520 : 420) : 470, x, y;
                if (W) { x = (i - (n - 1) / 2f) * (lb + 22); y = -Atas - 40; }
                else if (n == 2) { x = i == 0 ? -250 : 250; y = 480; }
                else { x = i % 2 == 0 ? -250 : 250; y = i < 2 ? 300 : 830; }
                Pilih(s, s.Pilih[i], x, y, lb, i);
            }
        }

        void Pilih(Soal s, Pilihan q, float x, float y, float lb, int i)
        {
            float k = lb / 420;
            var g = Gambar.Wadah(q.Nama, papan, x, y);
            g.transform.localScale = new Vector3(k, k, 1);
            int u = 30 + i * 30;
            var isi = Gambar.Wadah("Isi", g.transform, 0, m.Kandang ? -26 : -84);
            Transform pagar = null;
            if (m.Kandang) { Gambar.Buat("kandang", g.transform, 0, 0, 420, u); pagar = Gambar.Buat("pagar", g.transform, 0, 14, 420, u + 20).transform; }
            else Gambar.Buat("ubin", g.transform, 0, 0, 420, u);
            q.Gambarkan(isi.transform, u + 2);
            Tombol b = null;
            b = Tombol.Pasang(g, 410 * k, 400 * k, 0, -190 * k, () =>
            {
                if (kunci) return;
                if (q.Benar) Jalankan(Betul(s, isi.transform, pagar, x, y));
                else { coba++; b.Aktif = false; Suara.Salah(); Suara.Ucap("Coba yang lain, ya."); Gambar.Pudar(g.transform, .45f); Jalankan(Gerak.Geleng(g.transform)); }
            });
            Jalankan(Gerak.Muncul(g.transform, i * .08f));
        }

        IEnumerator Betul(Soal s, Transform isi, Transform pagar, float x, float y)
        {
            kunci = true;
            if (coba == 0) pertama++;
            Suara.Betul();
            tanya.text = Gambar.Pecah(s.Jawab, 22);
            Suara.Ucap(s.Jawab);
            if (pagar != null) Jalankan(Turun(pagar));
            Jalankan(Gerak.Kertas(akar, x, y - 260, 14));
            Jalankan(p.Sorak(2));
            yield return Gerak.Lompat(isi, 70, 2);
            var t = akar.Find("Titik" + ke);
            if (t != null) t.GetComponent<SpriteRenderer>().sprite = Gambar.Ambil("titik-isi");
            yield return new WaitForSeconds(1.5f);
            ke++;
            if (ke < N) { Tanya(); Ucap(); }
            else
            {
                selesai = true;
                int b = kecil || pertama >= 4 ? 3 : pertama >= 2 ? 2 : 1;
                PlayerPrefs.SetInt("bintang." + m.Id, Mathf.Max(b, PlayerPrefs.GetInt("bintang." + m.Id, 0)));
                PlayerPrefs.Save();
                Object.Destroy(akar.gameObject);
                akar = new GameObject("Hasil").transform;
                Susun();
            }
        }

        static IEnumerator Turun(Transform t)
        {
            var a = t.localPosition;
            yield return Gerak.Nilai(.4f, s => { if (t != null) { t.localPosition = a + Vector3.down * .8f * Gerak.Halus(s); Gambar.Pudar(t, 1 - s); } });
        }

        void Hasil()
        {
            int b = kecil || pertama >= 4 ? 3 : pertama >= 2 ? 2 : 1;
            string s = b == 3 ? "Luar biasa!" : b == 2 ? "Hebat!" : "Bagus!";
            float y = Atas + (W ? 210 : 420);
            Gambar.Label(akar, s, 0, y, 76, 60);
            for (int i = 0; i < 3; i++)
            {
                var g = Gambar.Buat(i < b ? "bintang" : "bintang-kosong", akar, (i - 1) * 210, y + (i == 1 ? 260 : 300), i == 1 ? 210 : 175, 60);
                Jalankan(Gerak.Muncul(g.transform, .3f + i * .22f));
            }
            var q = Tokoh.Buat("p", "pilot", akar, -170, y + (W ? 620 : 860), W ? 280 : 420, 50);
            var a = Tokoh.Buat("a", "pilot", akar, 170, y + (W ? 620 : 860), W ? 280 : 420, 51);
            Jalankan(q.Sorak(4)); Jalankan(a.Sorak(4));
            float ty = -Atas - (W ? 50 : 170);
            TombolTeks("Main lagi", W ? 230 : 0, W ? ty : ty - 170, "#FFDD8C", () => Inti.I.Buka(() => new Kuis(m)));
            TombolTeks("Pilih yang lain", W ? -230 : 0, ty, "#FFFFFF", Kembali);
            Suara.Menang();
            Jalankan(Gerak.Kertas(akar, 0, y + 200, 26));
            Nanti(.6f, () => Suara.Ucap(s + (b == 3 ? " Kamu dapat tiga bintang." : b == 2 ? " Kamu dapat dua bintang." : " Ayo main lagi.")));
        }

        void TombolTeks(string s, float x, float y, string w, System.Action a)
        {
            var g = Gambar.Wadah(s, akar, x, y);
            var o = Gambar.Buat("label", g.transform, 0, 0, 0, 70);
            o.transform.localScale = new Vector3(1.4f, 1.75f, 1);
            o.GetComponent<SpriteRenderer>().color = Gambar.Warna(w);
            Gambar.Tulis(g.transform, s, 0, -72, 48, 71, Gambar.Tinta);
            Tombol.Pasang(g, 420, 140, 0, -66, a);
        }

        public override void Siap() { Ucap(); }
        public override void Perbarui(float dt) { Suara.Perbarui(); }
        public override void Kembali() { Suara.Diam(); Inti.I.Buka(() => new Dalam()); }
        public override void UkuranBerubah() { if (kunci && !selesai && ke < N - 1) ke++; Tutup(); Bangun(); }
    }
}
