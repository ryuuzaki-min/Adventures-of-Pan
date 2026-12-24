extends Node
## Pemain otomatis: memainkan semuanya dengan ketukan sungguhan dan memotret layar.
## godot --path . res://alat/uji.tscn -- hp|tab|mendatar umur

var inti: Node
var nm := "hp"
var salah := 0

func _ready() -> void:
	var a := OS.get_cmdline_user_args()
	nm = a[0]
	get_window().size = {"hp": Vector2i(390, 844), "tab": Vector2i(800, 1200), "mendatar": Vector2i(1200, 740)}[nm]
	Simpan.c = ConfigFile.new()
	Simpan.taruh("umur", int(a[1]))
	await get_tree().process_frame
	inti = load("res://utama.tscn").instantiate()
	add_child(inti)
	await jeda(1.2)
	await foto("1-kampung")
	await ketuk_rumah("suara" if a[1] == "2" else "matematis")
	await jeda(4.2); await foto("2-tutup")
	await jeda(1.5)
	await ketuk_rumah("bahasa")
	await jeda(1.2); await foto("3-jalan")
	for i in 80:
		if inti.kini is Dalam and not inti.sibuk: break
		await jeda(0.1)
	cek(inti.kini is Dalam, "masuk rumah Bahasa")
	await jeda(0.9); await foto("4-dalam")
	for i in 3:
		var u: Array = Tombol.semua.filter(func(t: Tombol) -> bool: return t.kotak.size == Vector2(460, 430))
		await ketuk(u[i])
		await jeda(1.4)
		cek(inti.kini is Kuis, "permainan %d terbuka" % i)
		var q: Kuis = inti.kini
		for s in Kuis.N:
			await jeda(0.6)
			if s == 1: await foto("5-kuis%d" % i)
			var P: Array = q.soal[q.ke].pilih
			var T: Array = Tombol.semua.filter(func(t: Tombol) -> bool: return t.kotak.size == Vector2(410, 395) and not t.get_parent().get_parent().is_queued_for_deletion())
			cek(T.size() == P.size(), "jumlah pilihan %d/%d" % [T.size(), P.size()])
			var b := 0
			for j in P.size():
				if P[j].benar: b = j
			for t: Tombol in T: muat(t)
			if s == 0:
				await ketuk(T[(b + 1) % P.size()])
				await jeda(0.6)
				cek(not q.kunci, "salah tidak mengunci")
			await ketuk(T[b])
			await jeda(0.75)
			cek(q.kunci, "jawaban benar diterima")
			if s == 2: await foto("6-benar%d" % i)
			var k := q.ke
			for w in 60:
				if q.ke != k: break
				await jeda(0.1)
			if s == 3 and i == 1 and nm == "hp":
				get_window().size = Vector2i(844, 390); await jeda(0.4); await foto("8-putar"); get_window().size = Vector2i(390, 844); await jeda(0.4)
		cek(q.selesai, "selesai %d" % i)
		await jeda(1.5)
		if i == 0: await foto("7-hasil")
		q.kembali()
		await jeda(1.4)
	inti.kini.kembali()
	await jeda(1.6)
	cek(inti.kini is Desa, "kembali ke kampung"); await foto("9-pulang")
	print("SELESAI ", nm, " umur ", a[1], " kegagalan ", salah)
	get_tree().quit()

func cek(b: bool, s: String) -> void:
	if not b: salah += 1; print("GAGAL: ", s)

func muat(t: Tombol) -> void:
	var r: Rect2 = t.get_parent().get_global_transform_with_canvas() * t.kotak
	if not Rect2(Vector2(-3, -3), get_viewport().get_visible_rect().size + Vector2(6, 6)).encloses(r): salah += 1; print("KELUAR LAYAR ", r)

func jeda(s: float) -> void: await get_tree().create_timer(s).timeout

func foto(n: String) -> void:
	await RenderingServer.frame_post_draw
	get_viewport().get_texture().get_image().save_png("/tmp/kg/%s-%s.png" % [nm, n])

func ketuk_rumah(id: String) -> void:
	var d: Desa = inti.kini
	var r := d._cari(id)
	d.kam.y = r.y - 150; d._laju = 0
	await jeda(0.3)
	for t in Tombol.semua:
		if t.kotak.size == Vector2(400, 490) and t.get_parent().position.distance_to(Vector2(r.x - 540, r.y)) < 1:
			await ketuk(t)
			return

func ketuk(t: Tombol) -> void:
	var p: Vector2 = t.get_parent().get_global_transform_with_canvas() * t.kotak.get_center()
	for b: bool in [true, false]:
		var e := InputEventMouseButton.new()
		e.button_index = MOUSE_BUTTON_LEFT; e.position = p; e.global_position = p; e.pressed = b
		Input.parse_input_event(e)
		await jeda(0.08)
