class_name Kuis
extends Layar
## Kerangka permainan pilih gambar: lima soal, tidak ada kalah.

const N := 5
var m: Dictionary
var soal: Array = []
var kecil := Desa.umur() == 2
var ke := 0
var pertama := 0
var _coba := 0
var kunci := false
var selesai := false
var _papan: Node2D
var _tanya: Label
var _p: Tokoh
var _gy := 0.0


func _init(permainan: Dictionary) -> void:
	m = permainan
	var ada := {}
	for i in 400:
		if soal.size() >= N: break
		var s: Dictionary = m.buat.call(kecil)
		if not ada.has(s.kunci):
			ada[s.kunci] = 1
			soal.append(s)


func susun() -> void:
	var w := mendatar()
	if w: bidang(1800, 1080)
	else: bidang(1080, 1900)
	latar("latar-main")
	if selesai:
		_hasil()
		return
	bilah(m.nama, _ucap)
	for i in N: B.buat("titik-isi" if i < ke else "titik", isi, (i - 2) * 70, atas() + (215 if w else 250), 46, 3000).name = "Titik%d" % i
	var gx := 90.0
	_gy = atas() + (490.0 if w else 580.0)
	B.buat("gelembung", isi, gx, _gy, 640.0 if w else 780.0, 20)
	_tanya = B.tulis(isi, "", gx, _gy - (138.0 if w else 165.0), 48 if w else 60, 21, 560.0 if w else 640.0)
	_p = Tokoh.buat("p", "pilot", isi, -370.0 if w else -400.0, _gy + (30.0 if w else 90.0), 280.0 if w else 330.0, 25)
	_tampil()


## Kalimat panjang dikecilkan supaya tetap muat di gelembung.
func _isi_tanya(t: String) -> void:
	var u := 48 if mendatar() else 60
	if t.length() > 32: u = int(u * 0.8)
	_tanya.add_theme_font_size_override("font_size", u)
	_tanya.add_theme_constant_override("line_spacing", int(-u * 0.32))
	_tanya.text = t


func _ucap() -> void:
	if ke < N: Suara.ucap(soal[ke].ucap)


func _tampil() -> void:
	if _papan: _papan.queue_free()
	_papan = B.wadah(isi, 0, 0)
	_coba = 0
	kunci = false
	var s: Dictionary = soal[ke]
	_isi_tanya(s.tanya)
	var n: int = s.pilih.size()
	var baris := 1 if mendatar() else 2
	var y0 := _gy + (45.0 if mendatar() else 120.0)
	var tb := (bawah() - 40 - y0) / baris
	# Dua pilihan ditumpuk dan dibuat besar supaya mudah diketuk tangan kecil.
	var lb := minf(460.0 if n == 4 else 660.0, tb - 16)
	if mendatar(): lb = minf(lb, (lebar_layar().x / k - 30) / n - 24)
	for i in n:
		var kolom := n / baris
		var x := (i % kolom - (kolom - 1) / 2.0) * maxf(lb + 24, 400 if not mendatar() else 0)
		_pilihan(s, s.pilih[i], x, y0 + tb * (i / kolom) + tb / 2 + lb * 0.46, lb / 420, i)


func _pilihan(s: Dictionary, q: Dictionary, x: float, y: float, f: float, i: int) -> void:
	var g := B.wadah(_papan, x, y)
	g.scale = Vector2.ONE * f
	var z := 30 + i * 30
	var dalam := B.wadah(g, 0, -26 if m.kandang else -84)
	var pagar: Sprite2D
	if m.kandang:
		B.buat("kandang", g, 0, 0, 420, z)
		pagar = B.buat("pagar", g, 0, 14, 420, z + 20)
	else: B.buat("ubin", g, 0, 0, 420, z)
	q.gambarkan.call(dalam, z + 2)
	var b := Tombol.pasang(g, Rect2(-205, -385, 410, 395), Callable())
	b.aksi = func() -> void:
		if kunci: return
		if q.benar:
			_betul(s, dalam, pagar, Vector2(x, y - 240 * f))
			return
		_coba += 1
		b.aktif = false
		Suara.bunyi("salah")
		Suara.ucap("Coba yang lain, ya.")
		g.create_tween().tween_property(g, "modulate:a", 0.4, 0.3)
		B.geleng(g)
	B.muncul(g, i * 0.08)


func _betul(s: Dictionary, dalam: Node2D, pagar: Sprite2D, titik: Vector2) -> void:
	kunci = true
	if _coba == 0: pertama += 1
	Suara.bunyi("betul")
	Suara.ucap(s.jawab)
	_isi_tanya(s.jawab)
	if pagar:
		var t := pagar.create_tween().set_parallel()
		t.tween_property(pagar, "position:y", pagar.position.y + 80, 0.4)
		t.tween_property(pagar, "modulate:a", 0.0, 0.4)
	B.kertas(isi, titik.x, titik.y, 16)
	_p.sorak(2)
	B.lompat(dalam, 60, 2)
	(isi.get_node("Titik%d" % ke) as Sprite2D).texture = B.tekstur("titik-isi")
	# Waktu tunggu mengikuti panjang kalimat, supaya narasinya sempat selesai.
	var w := _papan.create_tween()
	w.tween_interval(2.0 + s.jawab.length() * 0.028)
	w.tween_callback(_lanjut)


func _lanjut() -> void:
	ke += 1
	if ke < N:
		_tampil()
		_ucap()
		return
	selesai = true
	Simpan.taruh("bintang." + m.id, maxi(_bintang(), Simpan.ambil("bintang." + m.id, 0)))
	_papan = null
	bangun()
	Suara.bunyi("menang")
	var b := _bintang()
	Suara.ucap(["", "Bagus! Ayo main lagi.", "Hebat! Kamu dapat dua bintang.", "Luar biasa! Kamu dapat tiga bintang."][b])


func _bintang() -> int: return 3 if kecil or pertama >= 4 else 2 if pertama >= 2 else 1


func _hasil() -> void:
	var w := mendatar()
	var b := _bintang()
	var y := atas() + (130.0 if w else 300.0)
	B.muncul(B.label(isi, ["", "Bagus!", "Hebat!", "Luar biasa!"][b], 0, y, 76, 60))
	for i in 3: B.muncul(B.buat("bintang" if i < b else "bintang-kosong", isi, (i - 1) * 210, y + (270 if i == 1 else 310), 210 if i == 1 else 175, 60), 0.3 + i * 0.22)
	var ty := bawah() - (70.0 if w else 330.0)
	if w: ty = bawah() - 190
	for q: Array in [["p", -170.0 if w else -240.0], ["a", 170.0 if w else 240.0]]: Tokoh.buat(q[0], "pilot", isi, q[1], ty - 70, 330.0 if w else 640.0, 50).sorak(4)
	_tombol("Main lagi", 260.0 if w else 0.0, bawah() - (90.0 if w else 270.0), Color("#FFDD8C"), func() -> void: inti.buka(Kuis.new(m)))
	_tombol("Pilih yang lain", -240.0 if w else 0.0, bawah() - (90.0 if w else 120.0), Color.WHITE, kembali)
	B.kertas(isi, 0, y + 250, 30)


func _tombol(s: String, x: float, y: float, c: Color, a: Callable) -> void:
	Tombol.pasang(B.label(isi, s, x, y, 52, 70, c), Rect2(-220, -65, 440, 130), a)


func siap() -> void: _ucap()


func kembali() -> void:
	Suara.diam()
	inti.buka(Dalam.new())


func ukuran_berubah() -> void:
	# Layar diputar di tengah jawaban benar: lanjutkan ke soal berikutnya.
	var lanjut := kunci and not selesai
	_papan = null
	if lanjut:
		if ke < N - 1: ke += 1
		else: selesai = true; Simpan.taruh("bintang." + m.id, maxi(_bintang(), Simpan.ambil("bintang." + m.id, 0)))
	bangun()
