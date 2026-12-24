class_name Tombol
extends Node
## Bidang ketuk milik induknya. kotak memakai ukuran rancangan di koordinat induk.

static var semua: Array[Tombol] = []
static var ditekan: Tombol
var kotak: Rect2
var aksi: Callable
var aktif := true
var _k := Vector2.ZERO


static func pasang(n: Node2D, r: Rect2, a: Callable) -> Tombol:
	var t := Tombol.new()
	t.kotak = r
	t.aksi = a
	n.add_child(t)
	return t


func _enter_tree() -> void: semua.append(self)


func _exit_tree() -> void:
	semua.erase(self)
	if ditekan == self: ditekan = null


static func tekan(p: Vector2) -> void:
	ditekan = null
	var dekat := INF
	for t in semua:
		var n := t.get_parent() as Node2D
		if not t.aktif or not n.is_visible_in_tree() or absf(n.scale.x) < 0.02: continue
		var q := n.get_global_transform_with_canvas().affine_inverse() * p
		if not t.kotak.has_point(q): continue
		var d := q.distance_squared_to(t.kotak.get_center())
		if d < dekat:
			dekat = d
			ditekan = t
	if ditekan:
		var n := ditekan.get_parent() as Node2D
		if ditekan._k == Vector2.ZERO: ditekan._k = n.scale
		n.create_tween().tween_property(n, "scale", ditekan._k * 0.93, 0.07)


static func lepas(jadi: bool) -> void:
	var t := ditekan
	ditekan = null
	if t == null: return
	var n := t.get_parent() as Node2D
	n.create_tween().tween_property(n, "scale", t._k, 0.12)
	if jadi and t.aktif:
		Suara.bunyi("ketuk")
		t.aksi.call()
