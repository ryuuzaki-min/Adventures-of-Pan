class_name Desa
extends Layar
## Beranda: kampung yang digulir. Ketuk rumah, lalu Panpan dan Akapan berjalan ke sana.

const BUNGA: Array[Color] = [Color("#FFB5A8"), Color.WHITE, Color("#CBC1F6"), Color("#FFDD8C"), Color("#FFC4D8")]
static var data: Dictionary
var asal := ""
var _goyang: Array[Sprite2D] = []
var _awan: Array[Sprite2D] = []
var _pintu := {}
var _p: Tokoh
var _a: Tokoh
var _pesan: Node2D
var _umur: Node2D
var _t := 0.0
var _laju := 0.0
var _jalan := false
var _zum := false
var _y := -1.0


static func umur() -> int: return Simpan.ambil("umur", 2)


func _init(dari := "") -> void: asal = dari


func susun() -> void:
	if data.is_empty(): data = JSON.parse_string(FileAccess.get_file_as_string("res://aset/data/kampung.json"))
	_goyang.clear(); _awan.clear(); _pintu.clear()
	_jalan = false; _zum = false; _pesan = null
	_skala()
	B.buat("latar", isi, 0, data.tinggi, 2400, -500)
	for q: Array in [[220, 330, 260], [760, 420, 190], [1250, 300, 230], [-260, 400, 220]]: _awan.append(B.buat("awan", isi, q[0] - 540, q[1], q[2], -400))
	B.buat("papan", isi, 30, 560, 330, -300)
	B.tulis(isi, "Kampung Bermain", 30, 467, 34, -299, 330)
	for b: Dictionary in data.bunga: B.buat("bunga", isi, b.x - 540, b.y, 58, -200).modulate = BUNGA[int(b.w) % 5]
	for q: Dictionary in data.pohon:
		var g := B.buat(q.g, isi, q.x - 540, q.y, 0, int(q.y))
		g.scale = Vector2.ONE * float(q.s)
		if q.g != "semak": _goyang.append(g)
	for r: Dictionary in data.rumah: _rumah(r)
	for q: Array in [[430, 1000, "#F59AC0"], [700, 1800, "#F7BE4F"], [420, 2500, "#A998EE"], [690, 3200, "#7CC0F0"]]:
		var u := Kupu.new()
		u.asal = Vector2(q[0] - 540, q[1]); u.position = u.asal; u.warna = Color(q[2]); u.z_index = 3700
		isi.add_child(u)
	var m := _cari(asal if asal else "bahasa")
	var s: Dictionary = data.jalan[_dekat(m.y + 96)]
	_p = Tokoh.buat("p", "pilot", isi, s.x - 585, s.y - 10, 132, int(s.y))
	_a = Tokoh.buat("a", "pilot", isi, s.x - 490, s.y + 15, 132, int(s.y) + 20)
	kam.y = _y if _y > 0 else float(s.y) - 250
	_umur = B.wadah(isi, 0, 0)
	B.buat("bulat", _umur, 0, 75, 150, 3800)
	var l := B.tulis(_umur, _teks_umur(), 0, -6, 42, 3801, 200)
	Tombol.pasang(_umur, Rect2(-85, -85, 170, 170), func() -> void:
		Simpan.taruh("umur", 4 if umur() == 2 else 2)
		l.text = _teks_umur()
		pesan("Untuk umur 2 sampai 3 tahun" if umur() == 2 else "Untuk umur 4 tahun ke atas", kam.y - 60))
	_batas()


func _teks_umur() -> String: return "2–3" if umur() == 2 else "4+"
func _skala() -> void: k = lebar_layar().y / 1160 if mendatar() else maxf(lebar_layar().x / 1080, lebar_layar().y / float(data.tinggi))


func _cari(id: String) -> Dictionary:
	for r: Dictionary in data.rumah:
		if r.id == id: return r
	return data.rumah[0]


func _dekat(y: float) -> int:
	var j := 0
	for i in data.jalan.size():
		if absf(data.jalan[i].y - y) < absf(data.jalan[j].y - y): j = i
	return j


func _rumah(r: Dictionary) -> void:
	var z := int(r.y)
	var g := B.wadah(isi, r.x - 540, r.y)
	B.buat("rumah-" + r.id, g, 0, 26, 0, z)
	if r.pintu:
		# Engsel di sisi kiri: pintu dibuka dengan mengecilkan lebarnya.
		var e := B.wadah(g, -r.pintuLebar / 2, -r.pintuNaik)
		B.buat("pintu-" + r.id, e, r.pintuLebar / 2, 0, r.pintuLebar, z + 1)
		_pintu[r.id] = e
	if r.id == "suara":
		B.buat("segera", g, 0, -250, 200, z + 2)
		B.tulis(g, "Segera", 0, -290, 36, z + 3, 200)
	B.label(g, r.nama, 0, 68, 38, 3600)
	Tombol.pasang(g, Rect2(-200, -390, 400, 490), func() -> void: _ketuk(r))


func _ketuk(r: Dictionary) -> void:
	if _jalan: return
	_jalan = true
	Suara.ucap(r.nama)
	# Rute: jalan utama sampai cabang rumah, lalu ke depan pintu.
	var awal := _p.position + Vector2(45, 10)
	var L := PackedVector2Array([awal])
	var i := _dekat(awal.y)
	var j := _dekat(r.y + 96)
	while i != j:
		L.append(Vector2(data.jalan[i].x - 540, data.jalan[i].y))
		i += 1 if j > i else -1
	L.append(Vector2(data.jalan[j].x - 540, r.y + 96))
	L.append(Vector2((r.x + 540) / 2 - 540, r.y + 84))
	L.append(Vector2(r.x - 540, r.y + 34))
	var c := Curve2D.new()
	c.bake_interval = 12
	for q in L:
		if c.point_count == 0 or c.get_point_position(c.point_count - 1).distance_to(q) > 1: c.add_point(q)
	var pj := maxf(1, c.get_baked_length())
	var ingat := [awal.x]
	var t := create_tween()
	t.tween_method(func(d: float) -> void:
		var q := c.sample_baked(d)
		var q2 := c.sample_baked(maxf(0, d - 95))
		var sisa := 1 - d / pj
		_taruh(_p, q + Vector2(-45, -10) * sisa, q.x - ingat[0])
		_taruh(_a, q2 + Vector2(50, 15) * sisa, q.x - ingat[0])
		ingat[0] = q.x
		kam.y = lerpf(kam.y, q.y - 200, 0.09), 0.0, pj, clampf(pj / 520, 0.5, 2.8)).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	await t.finished
	_p.langkah(false); _a.langkah(false)
	if not r.buka:
		var u := create_tween().set_parallel()
		u.tween_property(_p, "position:x", _p.position.x - 55, 0.25)
		u.tween_property(_a, "position", Vector2(r.x - 540 + 62, r.y + 50), 0.25)
		pesan("Panggung Suara segera dibuka!" if r.id == "suara" else "Rumah ini masih dibangun, ya!", r.y - 440)
		_jalan = false
		return
	Suara.bunyi("betul")
	_zum = true
	_umur.visible = false
	var z := create_tween().set_parallel().set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	if _pintu.has(r.id): z.tween_property(_pintu[r.id], "scale:x", 0.18, 0.4)
	for o: Tokoh in [_p, _a]:
		z.tween_property(o, "position", Vector2(r.x - 540, r.y + 4), 0.45).set_delay(0.3)
		z.tween_property(o, "modulate:a", 0.0, 0.3).set_delay(0.45)
	z.tween_property(self, "k", k * 2.4, 0.95)
	z.tween_property(self, "kam", Vector2(r.x - 540, r.y - 70), 0.95)
	await z.finished
	inti.buka(Dalam.new())


func _taruh(t: Tokoh, q: Vector2, dx: float) -> void:
	t.position = q
	t.z_index = int(q.y) + 5
	t.langkah(true, dx)


func pesan(s: String, y: float) -> void:
	if is_instance_valid(_pesan): _pesan.queue_free()
	Suara.ucap(s)
	var g := B.label(isi, s, 0, y, 44, 3850)
	_pesan = g
	B.muncul(g)
	var t := g.create_tween()
	t.tween_interval(2.6)
	t.tween_callback(g.queue_free)


func siap() -> void: Suara.ucap("Mau ke rumah mana lagi?" if asal else "Selamat datang di Kampung Bermain! Mau ke rumah mana?")


func ukuran_berubah() -> void:
	_y = kam.y
	bangun()


func seret(d: Vector2) -> void:
	if _jalan: return
	kam.y -= d.y
	_laju = lerpf(_laju, -d.y * 60, 0.4)


func _batas() -> void:
	var s := lebar_layar().y / 2 / k
	kam.y = clampf(kam.y, s, maxf(s, data.tinggi - s))
	var w := minf(lebar_layar().x / 2 / k, 620)
	_umur.position = Vector2(w - 100, kam.y - s + 105 + inti.poni / k)


func _process(d: float) -> void:
	_t += d
	if not inti.sedang_ditekan() and absf(_laju) > 5:
		kam.y += _laju * d
		_laju *= exp(-4 * d)
	if not _zum: _batas()
	letak()
	for i in _goyang.size(): _goyang[i].rotation = sin(_t * 0.9 + i * 1.3) * 0.022
	for i in _awan.size():
		_awan[i].position.x += (10 + i * 3) * d
		if _awan[i].position.x > 1350: _awan[i].position.x = -1350


func kembali() -> void:
	if OS.get_name() == "Android": get_tree().quit()
