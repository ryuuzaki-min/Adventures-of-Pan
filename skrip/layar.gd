class_name Layar
extends Node2D
## Satu layar penuh: kampung, isi rumah, atau permainan. Titik (0, 0) ada di tengah layar.

var inti: Node
var kam := Vector2.ZERO
var k := 1.0
var isi: Node2D


func lebar_layar() -> Vector2: return get_viewport_rect().size
func mendatar() -> bool: return lebar_layar().x > lebar_layar().y * 1.05
func atas() -> float: return -lebar_layar().y / 2 / k + inti.poni / k
func bawah() -> float: return lebar_layar().y / 2 / k
func kiri() -> float: return -lebar_layar().x / 2 / k


func _ready() -> void: bangun()


func bangun() -> void:
	if isi: isi.queue_free(); remove_child(isi)
	isi = B.wadah(self, 0, 0)
	kam = Vector2.ZERO
	susun()
	letak()


func susun() -> void: pass
func siap() -> void: pass
func kembali() -> void: pass
func seret(_d: Vector2) -> void: pass
func ukuran_berubah() -> void: bangun()


func letak() -> void:
	scale = Vector2.ONE * k
	position = lebar_layar() / 2 - kam * k


## Seluruh bidang rancangan selalu terlihat.
func bidang(w: float, h: float) -> void: k = minf(lebar_layar().x / w, lebar_layar().y / h)


func latar(n: String) -> void:
	var t := B.tekstur(n)
	var v := lebar_layar() / k
	var s := B.buat(n, isi, 0, 0, maxf(v.x, v.y * t.get_width() / t.get_height()) * 1.02, -100)
	s.position.y = t.get_height() * s.scale.y / 2


func bulat(ikon: String, x: float, y: float, a: Callable) -> Node2D:
	var g := B.wadah(isi, x, y)
	B.buat("bulat", g, 0, 62, 124, 3000)
	B.buat(ikon, g, 0, 50, 92, 3001)
	Tombol.pasang(g, Rect2(-80, -80, 160, 160), a)
	return g


## Tombol kembali, judul, dan tombol ulang suara.
func bilah(judul: String, ulang := Callable()) -> void:
	var y := atas() + 110
	var x := maxf(kiri() + 95, -860)
	bulat("panah", x, y, kembali)
	if ulang.is_valid(): bulat("ikon-suara", -x, y, ulang)
	B.label(isi, judul, 0, y, 46, 3000)
