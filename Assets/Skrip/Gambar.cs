using System.Collections.Generic;
using UnityEngine;

namespace Kampung
{
    /// Pembuat gambar dan tulisan. Koordinat rancangan memakai piksel dengan y ke bawah;
    /// 100 piksel = 1 satuan Unity. Titik tumpu semua gambar ada di tengah bawah.
    public static class Gambar
    {
        static readonly Dictionary<string, Sprite> simpan = new Dictionary<string, Sprite>();
        static Font huruf;
        static Material bahan;

        public static Color Warna(string h) { Color c; return ColorUtility.TryParseHtmlString(h, out c) ? c : Color.white; }
        public static readonly Color Tinta = new Color(.29f, .23f, .32f);

        public static Sprite Ambil(string n)
        {
            Sprite s;
            if (simpan.TryGetValue(n, out s) && s != null) return s;
            s = Resources.Load<Sprite>("Gambar/" + n);
            if (s == null) Debug.LogError("Gambar tidak ada: " + n);
            simpan[n] = s;
            return s;
        }

        public static GameObject Wadah(string nama, Transform induk, float x, float y)
        {
            var g = new GameObject(nama);
            g.transform.SetParent(induk, false);
            g.transform.localPosition = new Vector3(x / 100, -y / 100, 0);
            return g;
        }

        /// lebar = 0 berarti ukuran asli.
        public static GameObject Buat(string n, Transform induk, float x, float y, float lebar, int urutan)
        {
            var g = Wadah(n, induk, x, y);
            var r = g.AddComponent<SpriteRenderer>();
            if (bahan == null) bahan = Resources.Load<Material>("Sprit");
            if (bahan != null) r.sharedMaterial = bahan;
            r.sprite = Ambil(n);
            r.sortingOrder = urutan;
            if (lebar > 0 && r.sprite != null)
            {
                float k = lebar / 100 / r.sprite.bounds.size.x;
                g.transform.localScale = new Vector3(k, k, 1);
            }
            return g;
        }

        public static float Tinggi(GameObject g) { return g.GetComponent<SpriteRenderer>().sprite.bounds.size.y * g.transform.localScale.y * 100; }

        public static TextMesh Tulis(Transform induk, string isi, float x, float y, float ukuran, int urutan, Color c)
        {
            if (huruf == null) huruf = Resources.Load<Font>("Huruf/Baloo2");
            var g = Wadah("Tulisan", induk, x, y);
            var t = g.AddComponent<TextMesh>();
            t.font = huruf;
            t.fontSize = 72;
            t.characterSize = ukuran / 100 * 10 / 72;
            t.anchor = TextAnchor.MiddleCenter;
            t.alignment = TextAlignment.Center;
            t.lineSpacing = .82f;
            t.color = c;
            t.text = isi;
            var r = g.GetComponent<MeshRenderer>();
            r.sharedMaterial = huruf.material;
            r.sortingOrder = urutan;
            return t;
        }

        public static TextMesh Label(Transform induk, string isi, float x, float y, float ukuran, int urutan)
        {
            var g = Wadah("Label", induk, x, y);
            float k = ukuran / 38f, w = (isi.Length * 21f + 74) * k;
            var b = Buat("label", g.transform, 0, 42 * k, 0, urutan);
            b.transform.localScale = new Vector3(w / 300, k, 1);
            return Tulis(g.transform, isi, 0, 0, ukuran, urutan + 1, Tinta);
        }

        /// Memecah kalimat supaya muat di gelembung.
        public static string Pecah(string s, int maks)
        {
            var o = new System.Text.StringBuilder();
            int n = 0;
            foreach (var k in s.Split(' '))
            {
                if (n > 0 && n + k.Length + 1 > maks) { o.Append('\n'); n = 0; }
                else if (n > 0) { o.Append(' '); n++; }
                o.Append(k);
                n += k.Length;
            }
            return o.ToString();
        }

        public static void Pudar(Transform t, float a)
        {
            foreach (var r in t.GetComponentsInChildren<SpriteRenderer>()) { var c = r.color; c.a = a; r.color = c; }
            foreach (var r in t.GetComponentsInChildren<TextMesh>()) { var c = r.color; c.a = a; r.color = c; }
        }
    }
}
