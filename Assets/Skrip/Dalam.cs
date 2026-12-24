using UnityEngine;

namespace Kampung
{
    /// Di dalam rumah Bahasa: pilih permainan.
    public class Dalam : Layar
    {
        Tokoh p, a;

        protected override void Susun()
        {
            bool w = Inti.I.Lebar;
            KameraTetap(w ? 1800 : 1080, w ? 1080 : 1960);
            Latar("latar-dalam");
            Bilah("Rumah Bahasa", null);
            for (int i = 0; i < Isi.Bahasa.Length; i++)
            {
                var m = Isi.Bahasa[i];
                float x = w ? (i - 1) * 480 : i == 2 ? 0 : i == 0 ? -250 : 250, y = w ? 60 : i == 2 ? 330 : -150;
                var g = Gambar.Wadah("Ubin-" + m.Id, akar, x, y);
                Gambar.Buat("ubin", g.transform, 0, 0, 460, 10);
                var o = Gambar.Buat(m.Gambar, g.transform, 0, -130, 0, 11);
                var s = o.GetComponent<SpriteRenderer>().sprite.bounds.size;
                float k = 2f / Mathf.Max(s.x, s.y);
                o.transform.localScale = new Vector3(k, k, 1);
                Gambar.Tulis(g.transform, m.Nama, 0, -84, 44, 12, Gambar.Tinta);
                int b = PlayerPrefs.GetInt("bintang." + m.Id, 0);
                for (int j = 0; j < 3; j++) Gambar.Buat(j < b ? "bintang" : "bintang-kosong", g.transform, (j - 1) * 62, 34, 62, 13);
                Tombol.Pasang(g, 470, 420, 0, -190, () => Inti.I.Buka(() => new Kuis(m)));
                Jalankan(Gerak.Muncul(g.transform, .15f + i * .1f));
            }
            float ty = -Atas - (w ? 40 : 90), t = w ? 300 : 400;
            p = Tokoh.Buat("p", "sekolah", akar, w ? -640 : -200, ty, t, 40);
            a = Tokoh.Buat("a", "sekolah", akar, w ? 640 : 200, ty, t, 41);
            Tombol.Pasang(p.gameObject, 280, t, 0, -t / 2, () => { Suara.Ucap("Halo! Aku Panpan."); Jalankan(p.Sorak(1)); });
            Tombol.Pasang(a.gameObject, 280, t, 0, -t / 2, () => { Suara.Ucap("Halo! Aku Akapan."); Jalankan(a.Sorak(1)); });
        }

        public override void Siap() { Suara.Ucap("Ini rumah Bahasa. Mau main apa?"); }
        public override void Perbarui(float dt) { Suara.Perbarui(); }
        public override void Kembali() { Inti.I.Buka(() => new Desa("bahasa")); }
        public override void UkuranBerubah() { Tutup(); Bangun(); }
    }
}
