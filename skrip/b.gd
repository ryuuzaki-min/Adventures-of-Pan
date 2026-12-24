class_name B
## Pembuat gambar dan tulisan. Titik tumpu semua gambar ada di tengah bawah.

const TINTA := Color("#4A3B52")
static var _huruf: Font


static func tekstur(n: String) -> Texture2D:
	return load("res://aset/gambar/%s.png" % n)


## lebar = 0 berarti ukuran asli.
static func buat(n: String, induk: Node, x: float, y: float, lebar := 0.0, z := 0) -> Sprite2D:
	var s := Sprite2D.new()
	var t := tekstur(n)
	s.texture = t
	s.centered = false
	s.offset = Vector2(-t.get_width() / 2.0, -t.get_height())
	s.position = Vector2(x, y)
	if lebar > 0:
		s.scale = Vector2.ONE * lebar / t.get_width()
	s.z_index = z
	induk.add_child(s)
	return s


## Gambar dimuat dalam kotak sebesar u.
static func muat(n: String, induk: Node, x: float, y: float, u: float, z := 0) -> Sprite2D:
	var t := tekstur(n)
	return buat(n, induk, x, y, u * t.get_width() / maxf(t.get_width(), t.get_height()), z)


static func wadah(induk: Node, x: float, y: float) -> Node2D:
	var n := Node2D.new()
	n.position = Vector2(x, y)
	induk.add_child(n)
	return n


static func tulis(induk: Node, s: String, x: float, y: float, ukuran: float, z := 0, lebar := 900.0, warna := TINTA) -> Label:
	if _huruf == null:
		_huruf = load("res://aset/huruf/Baloo2.ttf")
	var l := Label.new()
	l.add_theme_font_override("font", _huruf)
	l.add_theme_font_size_override("font_size", int(ukuran))
	l.add_theme_color_override("font_color", warna)
	l.add_theme_constant_override("line_spacing", int(-ukuran * 0.32))
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	l.autowrap_mode = TextServer.AUTOWRAP_WORD
	l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	l.text = s
	l.size = Vector2(lebar, 400)
	l.position = Vector2(x - lebar / 2, y - 200)
	l.z_index = z
	induk.add_child(l)
	return l


## Tulisan di atas pil putih.
static func label(induk: Node, s: String, x: float, y: float, ukuran: float, z := 0, warna := Color.WHITE) -> Node2D:
	var g := wadah(induk, x, y)
	if _huruf == null:
		_huruf = load("res://aset/huruf/Baloo2.ttf")
	var w := _huruf.get_string_size(s, HORIZONTAL_ALIGNMENT_LEFT, -1, int(ukuran)).x + ukuran * 1.5
	var p := Panel.new()
	var g1 := StyleBoxFlat.new()
	g1.bg_color = warna
	g1.set_corner_radius_all(int(ukuran * 0.8))
	g1.corner_detail = 12
	g1.shadow_color = Color(TINTA, 0.22)
	g1.shadow_size = 1
	g1.shadow_offset = Vector2(0, ukuran * 0.12)
	p.add_theme_stylebox_override("panel", g1)
	p.mouse_filter = Control.MOUSE_FILTER_IGNORE
	p.size = Vector2(w, ukuran * 1.56)
	p.position = -p.size / 2
	p.z_index = z
	g.add_child(p)
	tulis(g, s, 0, ukuran * 0.03, ukuran, z + 1, w + 200)
	return g


static func muncul(n: Node2D, tunda := 0.0) -> void:
	var k := n.scale
	n.scale = k * 0.01
	var t := n.create_tween()
	t.tween_interval(maxf(tunda, 0.01))
	t.tween_property(n, "scale", k, 0.4).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)


## Lompat dengan memendek dan memanjang (titik tumpu di kaki).
static func lompat(n: Node2D, tinggi: float, kali: int) -> Tween:
	var p := n.position
	var k := n.scale
	var t := n.create_tween()
	for i in kali:
		t.tween_method(func(s: float) -> void:
			var y := sin(s * PI)
			var r := 0.9 if s < 0.12 or s > 0.88 else 1 + 0.07 * y
			n.position = p + Vector2(0, -y * tinggi)
			n.scale = Vector2(k.x * (2 - r), k.y * r), 0.0, 1.0, 0.42)
	t.tween_callback(func() -> void: n.position = p; n.scale = k)
	return t


static func geleng(n: Node2D) -> void:
	var p := n.position
	n.create_tween().tween_method(func(s: float) -> void: n.position.x = p.x + sin(s * TAU * 2) * 10 * (1 - s), 0.0, 1.0, 0.45)


## Beberapa potongan kertas warna lembut.
static func kertas(induk: Node, x: float, y: float, n: int) -> void:
	var c := CPUParticles2D.new()
	c.position = Vector2(x, y)
	c.texture = tekstur("potong")
	c.amount = n
	c.one_shot = true
	c.explosiveness = 0.95
	c.lifetime = 1.4
	c.direction = Vector2.UP
	c.spread = 65
	c.gravity = Vector2(0, 850)
	c.initial_velocity_min = 330
	c.initial_velocity_max = 640
	c.angular_velocity_min = -160
	c.angular_velocity_max = 160
	var g := Gradient.new()
	g.interpolation_mode = Gradient.GRADIENT_INTERPOLATE_CONSTANT
	g.offsets = PackedFloat32Array([0, 0.2, 0.4, 0.6, 0.8])
	g.colors = PackedColorArray([Color("#FFB5A8"), Color("#FFDD8C"), Color("#A8DDB5"), Color("#A9D7F5"), Color("#CBC1F6")])
	c.color_initial_ramp = g
	var f := Gradient.new()
	f.offsets = PackedFloat32Array([0, 0.65, 1])
	f.colors = PackedColorArray([Color.WHITE, Color.WHITE, Color(1, 1, 1, 0)])
	c.color_ramp = f
	c.z_index = 3900
	induk.add_child(c)
	c.finished.connect(c.queue_free)
	c.emitting = true
