# Kampung Panpan (Unity)

Beranda kampung dan permainan rumah Bahasa untuk Petualangan Panpan dan Akapan, dibuat dengan Unity 6.3 LTS (6000.3.30f1). Versi: lihat `versi.txt`.

## Merakit di GitHub (tanpa komputer sendiri)

Setiap kali cabang `unity` berubah, GitHub merakit versi web (`/kampung/` di GitHub Pages) dan APK uji coba. Perlu tiga rahasia di **Settings > Secrets and variables > Actions**:

| Nama | Isi |
|---|---|
| `UNITY_LICENSE` | seluruh isi berkas `Unity_lic.ulf` |
| `UNITY_EMAIL` | email akun Unity |
| `UNITY_PASSWORD` | kata sandi akun Unity |

Berkas `Unity_lic.ulf` dibuat oleh Unity Hub: **Preferences > Licenses > Add > Get a free personal license**. Di Windows letaknya `C:\ProgramData\Unity\Unity_lic.ulf`. Jangan simpan berkas atau kata sandinya di repo.

## Membuka di Unity Editor

Buka folder ini dari Unity Hub, pilih menu **Kampung > Siapkan proyek**, lalu tekan Play.

## Susunan

- `Assets/Skrip/`: Inti (layar dan ketukan), Desa (kampung), Dalam (isi rumah), Kuis (kerangka permainan), Isi (soal), Tokoh, Gambar, Gerak, Suara.
- `Assets/Resources/`: gambar, huruf, musik, dan tata letak (`Data/kampung.json`).
- `Assets/Editor/Rakit.cs`: pengaturan proyek dan perakitan.
- `alat/`: pembuat aset (`gambar.py`), pratinjau (`pratinjau.py`), dan potret hasil rakitan (`potret.py`).

Semua adegan dibuat lewat kode, jadi tidak ada adegan yang perlu diedit di Editor.

Hak cipta dilindungi. Huruf Baloo 2 memakai lisensi OFL (lihat `Assets/Resources/Huruf`).
