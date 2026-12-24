class_name Tokoh
extends Node2D
## Panpan (p) atau Akapan (a): berdiri bernapas, berjalan berayun, dan bersorak.

var badan: Sprite2D
var _diam: Texture2D
var _jalan: Texture2D
var _k := 1.0
var _fase := 0.0
var _arah := 1.0
var _melangkah := false


static func buat(kode: String, baju: String, induk: Node, x: float, y: float, tinggi: float, z: int) -> Tokoh:
	var t := Tokoh.new()
	t.position = Vector2(x, y)
	induk.add_child(t)
	var b := B.buat("putih", t, 0, 4)
	b.modulate = Color(0.25, 0.42, 0.3, 0.0)
	t.badan = B.buat("%s-%s-depan" % [kode, baju], t, 0, 0)
	t._diam = t.badan.texture
	t._jalan = B.tekstur("%s-pilot-jalan" % kode) if baju == "pilot" else t._diam
	t._k = tinggi / t._diam.get_height()
	t._fase = 1.7 if kode == "a" else 0.0
	t.badan.scale = Vector2.ONE * t._k
	t.z_index = z
	return t


func langkah(ya: bool, dx := 0.0) -> void:
	if absf(dx) > 0.2: _arah = signf(dx)
	if ya == _melangkah: return
	_melangkah = ya
	badan.texture = _jalan if ya else _diam
	badan.offset = Vector2(-badan.texture.get_width() / 2.0, -badan.texture.get_height())


func _process(d: float) -> void:
	_fase += d
	queue_redraw()
	if _melangkah:
		var s := sin(_fase * 11)
		badan.position.y = -absf(s) * 7
		badan.rotation = s * 0.06
		badan.scale = Vector2(_k * _arah, _k)
	else:
		var n := sin(_fase * 2.1) * 0.012
		badan.position.y = 0
		badan.rotation = 0
		badan.scale = Vector2(_k * (1 - n), _k * (1 + n))


## Bayangan lembut di kaki.
func _draw() -> void:
	var w := _diam.get_width() * _k * 0.3
	draw_set_transform(Vector2.ZERO, 0, Vector2(1, 0.24))
	draw_circle(Vector2.ZERO, w, Color(0.16, 0.3, 0.2, 0.22), true, -1, true)


func sorak(kali: int) -> void: B.lompat(self, 60, kali)
