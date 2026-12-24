# Kampung Panpan (Godot)

Beranda kampung dan permainan rumah Bahasa untuk Petualangan Panpan dan Akapan, dibuat dengan Godot 4.7.2 (gratis, sumber terbuka, tanpa akun). Versi ada di `project.godot`.

- **Merakit:** otomatis di GitHub setiap kali cabang `godot` berubah. Versi web terbit di `/kampung/`, APK di rilis uji coba `kampung-v...`.
- **Di komputer:** `bash alat/pasang_godot.sh`, lalu `bash rakit.sh` untuk versi web, atau buka folder ini di Godot dan tekan Play.
- **Uji otomatis:** `bash alat/uji.sh "hp 2" "hp 4" "tab 2" "mendatar 4"` memainkan semuanya dan memotret layar ke `/tmp/kg`. `python3 alat/uji_web.py` menguji rakitan web dengan sentuhan dan tanpa internet.
- **Susunan:** `skrip/inti.gd` (pergantian layar dan ketukan), `desa.gd` (kampung), `dalam.gd` (isi rumah), `kuis.gd` (kerangka permainan), `isi.gd` (soal), `tokoh.gd`, `suara.gd`, `simpan.gd`, `b.gd` (pembuat gambar). Tata letak kampung di `aset/data/kampung.json`, gambarnya dibuat `alat/gambar.py`.

Hak cipta dilindungi. Huruf Baloo 2 memakai lisensi OFL. Godot memakai lisensi MIT (pemberitahuannya di https://godotengine.org/license).
