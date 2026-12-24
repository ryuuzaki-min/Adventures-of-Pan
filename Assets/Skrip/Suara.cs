using System.Runtime.InteropServices;
using UnityEngine;

namespace Kampung
{
    /// Narasi memakai suara Bahasa Indonesia dari perangkat; efek suara dibuat lewat kode.
    public static class Suara
    {
        static AudioSource efek, musik;
        static AudioClip ketuk, betul, salah, menang;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void KampungUcap(string s);
        [DllImport("__Internal")] static extern void KampungDiam();
#elif UNITY_ANDROID && !UNITY_EDITOR
        class Siap : AndroidJavaProxy
        {
            public Siap() : base("android.speech.tts.TextToSpeech$OnInitListener") { }
            public void onInit(int status) { hasil = status; }
        }
        static AndroidJavaObject tts;
        static volatile int hasil = -99;
        static bool bahasa;
        static string tunggu;
#endif

        public static void Siapkan(GameObject g)
        {
            efek = g.AddComponent<AudioSource>();
            musik = g.AddComponent<AudioSource>();
            ketuk = Nada(new[] { 660f }, .07f, .16f);
            betul = Nada(new[] { 523f, 659f, 784f }, .11f, .2f);
            salah = Nada(new[] { 330f, 294f }, .13f, .12f);
            menang = Nada(new[] { 523f, 659f, 784f, 1047f }, .15f, .22f);
            musik.clip = Resources.Load<AudioClip>("Suara/musik");
            musik.loop = true; musik.volume = .12f;
            if (musik.clip != null) musik.Play();
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", up.GetStatic<AndroidJavaObject>("currentActivity"), new Siap());
            }
            catch (System.Exception e) { Debug.LogWarning("Suara perangkat tidak tersedia: " + e.Message); }
#endif
        }

        static AudioClip Nada(float[] f, float lama, float keras)
        {
            const int R = 44100;
            int n = (int)(R * lama), ekor = R / 5;
            var d = new float[n * f.Length + ekor];
            for (int i = 0; i < f.Length; i++)
                for (int j = 0; j < n + ekor && i * n + j < d.Length; j++)
                {
                    float t = j / (float)R, a = Mathf.Min(1, t * 180) * Mathf.Exp(-t * 11);
                    d[i * n + j] += (Mathf.Sin(2 * Mathf.PI * f[i] * t) + .3f * Mathf.Sin(4 * Mathf.PI * f[i] * t)) * a * keras;
                }
            var c = AudioClip.Create("nada", d.Length, 1, R, false);
            c.SetData(d, 0);
            return c;
        }

        public static void Ketuk() { efek.PlayOneShot(ketuk); }
        public static void Betul() { efek.PlayOneShot(betul); }
        public static void Salah() { efek.PlayOneShot(salah); }
        public static void Menang() { efek.PlayOneShot(menang); }

        public static void Ucap(string s)
        {
            s = s.Replace('\n', ' ');
#if UNITY_WEBGL && !UNITY_EDITOR
            KampungUcap(s);
#elif UNITY_ANDROID && !UNITY_EDITOR
            tunggu = s;
            Perbarui();
#else
            Debug.Log("Narasi: " + s);
#endif
        }

        /// Di Android, mesin suara butuh waktu untuk siap; kalimat terakhir ditunggu sampai siap.
        public static void Perbarui()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (tts == null || hasil != 0 || tunggu == null) return;
            if (!bahasa) { using (var l = new AndroidJavaObject("java.util.Locale", "id", "ID")) tts.Call<int>("setLanguage", l); tts.Call<int>("setSpeechRate", .92f); bahasa = true; }
            using (var b = new AndroidJavaObject("android.os.Bundle")) tts.Call<int>("speak", tunggu, 0, b, "kampung");
            tunggu = null;
#endif
        }

        public static void Diam()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            KampungDiam();
#elif UNITY_ANDROID && !UNITY_EDITOR
            tunggu = null;
            if (tts != null && hasil == 0) tts.Call<int>("stop");
#endif
        }
    }
}
