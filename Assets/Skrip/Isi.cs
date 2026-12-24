using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    /// Satu pilihan jawaban.
    public class Pilihan { public string Nama; public bool Benar; public Action<Transform, int> Gambarkan; }

    public class Soal { public string Kunci, Tanya, Ucap, Jawab; public Pilihan[] Pilih; }

    /// Isi permainan rumah Bahasa. Permainan lain memakai kerangka Kuis yang sama.
    public static class Isi
    {
        public class Permainan { public string Id, Nama, Gambar; public bool Kandang; public Func<bool, Soal> Buat; }

        public static readonly Permainan[] Bahasa =
        {
            new Permainan { Id = "dengar", Nama = "Dengar dan Tunjuk", Gambar = "h-kucing", Kandang = true, Buat = Dengar },
            new Permainan { Id = "lawan", Nama = "Lawan Kata", Gambar = "r-buku-terbuka", Buat = Lawan },
            new Permainan { Id = "dimana", Nama = "Di Mana Kucing?", Gambar = "kotak-tutup", Buat = DiMana }
        };

        // nama, gambar, kelompok
        static readonly string[][] benda =
        {
            new[] { "Kucing", "h-kucing", "h" }, new[] { "Anjing", "h-anjing", "h" }, new[] { "Ayam", "h-ayam", "h" }, new[] { "Bebek", "h-bebek", "h" },
            new[] { "Sapi", "h-sapi", "h" }, new[] { "Gajah", "h-gajah", "h" }, new[] { "Kelinci", "h-kelinci", "h" }, new[] { "Kuda", "h-kuda", "h" },
            new[] { "Monyet", "h-monyet", "h" }, new[] { "Panda", "h-panda", "h" }, new[] { "Katak", "h-katak", "h" },
            new[] { "Apel", "k-apel", "b" }, new[] { "Pisang", "k-pisang", "b" }, new[] { "Jeruk", "k-jeruk", "b" }, new[] { "Semangka", "k-semangka", "b" },
            new[] { "Mobil", "k-mobil", "v" }, new[] { "Bus", "k-bus", "v" }, new[] { "Sepeda", "k-sepeda", "v" }, new[] { "Perahu", "k-perahu", "v" },
            new[] { "Buku", "b-buku", "d" }, new[] { "Bantal", "b-bantal", "d" }, new[] { "Gelas", "b-gelas", "d" }, new[] { "Bola", "b-bola-pantai", "d" }
        };

        public static void Acak<T>(IList<T> L) { for (int i = L.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); var t = L[i]; L[i] = L[j]; L[j] = t; } }

        static Action<Transform, int> Satu(string g, float skala)
        {
            return (t, u) =>
            {
                var o = Gambar.Buat(g, t, 0, 0, 0, u);
                var s = o.GetComponent<SpriteRenderer>().sprite.bounds.size;
                float k = 2.3f * skala / Mathf.Max(s.x, s.y);
                o.transform.localScale = new Vector3(k, k, 1);
            };
        }

        static Soal Dengar(bool kecil)
        {
            var L = new List<string[]>(benda);
            Acak(L);
            var a = L[0];
            var P = new List<Pilihan> { new Pilihan { Nama = a[0], Benar = true, Gambarkan = Satu(a[1], 1) } };
            // Umur 2-3: dua pilihan yang kelompoknya berbeda, supaya jelas bedanya.
            for (int i = 1; i < L.Count && P.Count < (kecil ? 2 : 4); i++)
                if (!kecil || L[i][2] != a[2]) P.Add(new Pilihan { Nama = L[i][0], Gambarkan = Satu(L[i][1], 1) });
            Acak(P);
            string n = a[0].ToLower();
            return new Soal { Kunci = a[0], Tanya = "Mana " + n + "?", Ucap = a[0] + ". Mana " + n + "?", Jawab = "Betul! Ini " + n + ".", Pilih = P.ToArray() };
        }

        static Action<Transform, int> Banyak(int n)
        {
            return (t, u) =>
            {
                for (int i = 0; i < n; i++) Gambar.Buat("k-apel", t, n == 1 ? 0 : (i % 3 - 1) * 78, n == 1 ? -60 : -(i / 3) * 84 - 20, 80, u + i);
            };
        }

        static Soal Lawan(bool kecil)
        {
            var K = new[] { new[] { "besar", "kecil" }, new[] { "terbuka", "tertutup" }, new[] { "berantakan", "rapi" }, new[] { "banyak", "sedikit" } };
            var G = new[]
            {
                new[] { Satu("h-gajah", 1.05f), Satu("h-gajah", .45f) }, new[] { Satu("r-buku-terbuka", 1), Satu("r-buku-tertutup", 1) },
                new[] { Satu("r-selimut-berantakan", 1), Satu("r-selimut-terlipat", 1) }, new[] { Banyak(6), Banyak(1) }
            };
            int i = UnityEngine.Random.Range(0, K.Length), s = UnityEngine.Random.Range(0, 2);
            string a = K[i][s], b = K[i][1 - s];
            var P = new List<Pilihan> { new Pilihan { Nama = a, Benar = true, Gambarkan = G[i][s] }, new Pilihan { Nama = b, Gambarkan = G[i][1 - s] } };
            Acak(P);
            string t = kecil ? "Mana yang " + a + "?" : "Lawan kata " + b + "?";
            return new Soal { Kunci = a, Tanya = t, Ucap = kecil ? t : "Mana lawan kata " + b + "?", Jawab = kecil ? "Betul! Yang ini " + a + ", yang itu " + b + "." : "Betul! Lawan kata " + b + " adalah " + a + ".", Pilih = P.ToArray() };
        }

        static Action<Transform, int> Adegan(string hewan, string t, string p)
        {
            return (g, u) =>
            {
                if (t == "meja")
                {
                    Gambar.Buat("meja", g, p == "samping" ? -50 : 0, 0, p == "samping" ? 190 : 260, u + 2);
                    if (p == "atas") Gambar.Buat(hewan, g, 0, -138, 118, u + 3);
                    else if (p == "bawah") Gambar.Buat(hewan, g, 0, 0, 104, u + 1);
                    else Gambar.Buat(hewan, g, 100, 0, 108, u + 3);
                }
                else if (p == "dalam")
                {
                    Gambar.Buat("kotak-belakang", g, 0, -118, 190, u);
                    Gambar.Buat(hewan, g, 0, -70, 128, u + 1);
                    Gambar.Buat("kotak-depan", g, 0, 0, 190, u + 2);
                }
                else
                {
                    Gambar.Buat("kotak-tutup", g, p == "samping" ? -56 : 0, 0, 150, u);
                    if (p == "atas") Gambar.Buat(hewan, g, 0, -112, 118, u + 1); else Gambar.Buat(hewan, g, 84, 0, 108, u + 1);
                }
            };
        }

        static Soal DiMana(bool kecil)
        {
            var H = new[] { "Kucing", "Bebek", "Kelinci", "Anjing" };
            string h = H[UnityEngine.Random.Range(0, H.Length)], g = "h-" + h.ToLower();
            var A = new List<string[]> { new[] { "meja", "atas" }, new[] { "meja", "bawah" }, new[] { "kotak", "dalam" }, new[] { "kotak", "atas" } };
            if (!kecil) { A.Add(new[] { "meja", "samping" }); A.Add(new[] { "kotak", "samping" }); }
            Acak(A);
            var a = A[0];
            var P = new List<Pilihan>();
            for (int i = 0; i < A.Count && P.Count < (kecil ? 2 : 4); i++)
                if (i == 0 || !kecil || A[i][0] == a[0]) P.Add(new Pilihan { Nama = h + " di " + A[i][1] + " " + A[i][0], Benar = i == 0, Gambarkan = Adegan(g, A[i][0], A[i][1]) });
            Acak(P);
            string k = h + " di " + a[1] + " " + a[0];
            return new Soal { Kunci = k, Tanya = k + ".\nYang mana?", Ucap = k + ". Yang mana?", Jawab = "Betul! " + k + ".", Pilih = P.ToArray() };
        }
    }
}
