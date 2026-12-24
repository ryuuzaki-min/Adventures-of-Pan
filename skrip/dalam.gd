class_name Dalam
extends Layar
## Di dalam rumah Bahasa: pilih permainan.


func susun() -> void:
	var w := mendatar()
	if w: bidang(1800, 1080)
	else: bidang(1080, 1900)
	latar("latar-dalam")
	bilah("Rumah Bahasa")
	var L := Isi.bahasa()
	var ty := bawah() - (40 if w else 90)
	var tt := 270.0 if w else 400.0
	var y0 := atas() + 210
	var sisa := ty - tt - 40 - y0
	for i in L.size():
		var m: Dictionary = L[i]
		var x: float = (i - 1) * 480.0 if w else [-250.0, 250.0, 0.0][i]
		var y := y0 + sisa * 0.5 + 200 if w else y0 + sisa * (0.25 if i < 2 else 0.75) + 200
		var g := B.wadah(isi, x, y)
		B.buat("ubin", g, 0, 0, 460, 10)
		B.muat(m.gambar, g, 0, -130, 200, 11)
		B.tulis(g, m.nama, 0, -84, 44, 12, 440)
		var b: int = Simpan.ambil("bintang." + m.id, 0)
		for j in 3: B.buat("bintang" if j < b else "bintang-kosong", g, (j - 1) * 66, 52, 66, 13)
		Tombol.pasang(g, Rect2(-230, -395, 460, 430), func() -> void: inti.buka(Kuis.new(m)))
		B.muncul(g, 0.2 + i * 0.1)
	for q: Array in [["p", -1, "Halo! Aku Panpan."], ["a", 1, "Halo! Aku Akapan."]]:
		var t := Tokoh.buat(q[0], "sekolah", isi, q[1] * (640.0 if w else 200.0), ty, tt, 40)
		Tombol.pasang(t, Rect2(-130, -tt, 260, tt), func() -> void: Suara.ucap(q[2]); t.sorak(1))


func siap() -> void: Suara.ucap("Ini rumah Bahasa. Mau main apa?")
func kembali() -> void: inti.buka(Desa.new("bahasa"))
