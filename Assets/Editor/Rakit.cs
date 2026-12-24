using System;
using System.IO;
using System.Xml;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Perakitan dari baris perintah (GitHub Actions) dan dari menu Kampung di Editor.
public static class Rakit
{
    const string Adegan = "Assets/Utama.unity";

    [MenuItem("Kampung/Siapkan proyek")]
    public static void Siapkan()
    {
        if (!File.Exists("Assets/Resources/Sprit.mat"))
            AssetDatabase.CreateAsset(new Material(Shader.Find("Sprites/Default")), "Assets/Resources/Sprit.mat");
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(s, Adegan);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Adegan, true) };

        PlayerSettings.companyName = "Hernawan";
        PlayerSettings.productName = "Kampung Panpan";
        PlayerSettings.bundleVersion = File.ReadAllText("versi.txt").Trim();
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.SplashScreen.show = false;
        var ikon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Gambar/p-senang.png");
        if (ikon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { ikon }, IconKind.Any);
        // Masukan lama (Input) dipakai, jadi tidak perlu paket tambahan.
        var o = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var a = o.FindProperty("activeInputHandler");
        if (a != null) { a.intValue = 0; o.ApplyModifiedPropertiesWithoutUndo(); }

        PlayerSettings.WebGL.template = "PROJECT:Kampung";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "id.pulautebak.kampung");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.forceInternetPermission = false;
        var v = Version.Parse(PlayerSettings.bundleVersion);
        PlayerSettings.Android.bundleVersionCode = v.Major * 10000 + v.Minor * 100 + Math.Max(0, v.Build);
        AssetDatabase.SaveAssets();
    }

    public static void Web() { Jalankan(BuildTarget.WebGL, "build/WebGL/WebGL"); }
    public static void Android() { Jalankan(BuildTarget.Android, "build/Android/kampung-panpan.apk"); }

    static void Jalankan(BuildTarget t, string keluar)
    {
        bool jadi = false;
        try
        {
            Siapkan();
            var arg = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(arg, "-customBuildPath");
            if (i >= 0 && i + 1 < arg.Length) keluar = arg[i + 1];
            if (t == BuildTarget.Android) { EditorUserBuildSettings.buildAppBundle = false; if (!keluar.EndsWith(".apk")) keluar += ".apk"; }
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(keluar)));
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Adegan }, target = t, targetGroup = BuildPipeline.GetBuildTargetGroup(t), locationPathName = keluar, options = BuildOptions.None });
            Debug.Log("Hasil rakitan: " + r.summary.result + ", " + r.summary.totalSize / 1048576 + " MB, galat " + r.summary.totalErrors);
            jadi = r.summary.result == BuildResult.Succeeded;
        }
        catch (Exception e) { Debug.LogException(e); }
        if (Application.isBatchMode) EditorApplication.Exit(jadi ? 0 : 1);
    }
}

/// Aturan impor gambar: sprite bertumpu di tengah bawah, 100 piksel per satuan, dikompresi ASTC.
public class ImporGambar : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Gambar/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.spritePixelsPerUnit = 100;
        t.mipmapEnabled = true;
        t.alphaIsTransparency = true;
        t.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings();
        t.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        t.SetTextureSettings(s);
        foreach (var n in new[] { "Android", "WebGL" })
            t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = n, overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_5x5 });
    }
}

/// Aplikasi tetap tanpa internet, dan boleh memakai mesin suara (text-to-speech) di perangkat.
public class ManifesKampung : IPostGenerateGradleAndroidProject
{
    public int callbackOrder { get { return 1; } }

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        const string A = "http://schemas.android.com/apk/res/android", T = "http://schemas.android.com/tools";
        string f = Path.Combine(path, "src/main/AndroidManifest.xml");
        var d = new XmlDocument();
        d.Load(f);
        var m = d.DocumentElement;
        m.SetAttribute("xmlns:tools", T);
        foreach (var n in new[] { "android.permission.INTERNET", "android.permission.ACCESS_NETWORK_STATE" })
        {
            for (int j = m.ChildNodes.Count - 1; j >= 0; j--)
            {
                var k = m.ChildNodes[j] as XmlElement;
                if (k != null && k.Name == "uses-permission" && k.GetAttribute("name", A) == n) m.RemoveChild(k);
            }
            var e = d.CreateElement("uses-permission");
            e.SetAttribute("name", A, n);
            e.SetAttribute("node", T, "remove");
            m.AppendChild(e);
        }
        var q = d.CreateElement("queries");
        var i = d.CreateElement("intent");
        var c = d.CreateElement("action");
        c.SetAttribute("name", A, "android.intent.action.TTS_SERVICE");
        i.AppendChild(c); q.AppendChild(i); m.AppendChild(q);
        d.Save(f);
    }
}
