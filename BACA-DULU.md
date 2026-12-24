# Kampung Panpan (Unity)

Beranda kampung dan permainan rumah Bahasa untuk Petualangan Panpan dan Akapan, dibuat dengan Unity 6.3 LTS (6000.3.30f1). Versi: lihat `versi.txt`.

## Merakit di GitHub (tanpa komputer sendiri)

Setiap kali cabang `unity` berubah, GitHub memeriksa kodenya, lalu merakit versi web (`/kampung/` di GitHub Pages) dan APK uji coba. Tidak perlu memasang Unity atau Unity Hub. Yang diperlukan hanya dua rahasia di **Settings > Secrets and variables > Actions**:

| Nama | Isi |
|---|---|
| `UNITY_USERNAME` | email akun Unity |
| `UNITY_PASSWORD` | kata sandi akun Unity |

Pakai akun Unity khusus untuk perakitan, dengan kata sandi yang tidak dipakai di tempat lain dan tanpa verifikasi dua langkah. Jangan simpan kata sandinya di repo.

## Membuka di Unity Editor

Buka folder ini dari Unity Hub, pilih menu **Kampung > Siapkan proyek**, lalu tekan Play.

## Susunan

- `Assets/Skrip/`: Inti (layar dan ketukan), Desa (kampung), Dalam (isi rumah), Kuis (kerangka permainan), Isi (soal), Tokoh, Gambar, Gerak, Suara.
- `Assets/Resources/`: gambar, huruf, musik, dan tata letak (`Data/kampung.json`).
- `Assets/Editor/Rakit.cs`: pengaturan proyek dan perakitan.
- `alat/`: pembuat aset (`gambar.py`), pratinjau (`pratinjau.py`), dan potret hasil rakitan (`potret.py`).

Semua adegan dibuat lewat kode, jadi tidak ada adegan yang perlu diedit di Editor.

Hak cipta dilindungi. Huruf Baloo 2 memakai lisensi OFL (lihat `Assets/Resources/Huruf`).
