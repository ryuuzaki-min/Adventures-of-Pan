extends Node2D
## Titik awal: pergantian layar, tirai, dan ketukan.

var kini: Layar
var poni := 0.0
var sibuk := true
var _tirai := ColorRect.new()
var _awal := Vector2.ZERO
var _tekan := false
var _seret := false


func _ready() -> void:
	randomize()
	var c := CanvasLayer.new()
	c.layer = 10
	add_child(c)
	_tirai.color = Color("#FFF6E4")
	_tirai.set_anchors_preset(Control.PRESET_FULL_RECT)
	_tirai.mouse_filter = Control.MOUSE_FILTER_IGNORE
	c.add_child(_tirai)
	_hitung_poni()
	get_viewport().size_changed.connect(_ukuran)
	_pasang(Desa.new())
	_buka_tirai()


func _hitung_poni() -> void:
	if OS.get_name() == "Android":
		poni = float(DisplayServer.get_display_safe_area().position.y)


func _ukuran() -> void:
	_hitung_poni()
	if kini: kini.ukuran_berubah()


func _pasang(l: Layar) -> void:
	if kini:
		remove_child(kini)
		kini.queue_free()
	kini = l
	l.inti = self
	add_child(l)


func _buka_tirai() -> void:
	var t := create_tween()
	t.tween_interval(0.08)
	t.tween_property(_tirai, "color:a", 0.0, 0.4)
	await t.finished
	sibuk = false
	kini.siap()


## Tirai krem menutup pelan, layar diganti, lalu membuka lagi.
func buka(l: Layar) -> void:
	if sibuk: return
	sibuk = true
	var t := create_tween()
	t.tween_property(_tirai, "color:a", 1.0, 0.28)
	await t.finished
	_pasang(l)
	_buka_tirai()


func _unhandled_input(e: InputEvent) -> void:
	if e.is_action_pressed("ui_cancel"):
		if not sibuk: kini.kembali()
	elif e is InputEventMouseButton and e.button_index == MOUSE_BUTTON_LEFT:
		if e.pressed:
			if sibuk: return
			_tekan = true
			_seret = false
			_awal = e.position
			Tombol.tekan(e.position)
		elif _tekan:
			_tekan = false
			if not _seret: Tombol.lepas(not sibuk)
	elif e is InputEventMouseMotion and _tekan:
		if not _seret and e.position.distance_to(_awal) > 32 * kini.k:
			_seret = true
			Tombol.lepas(false)
		if _seret: kini.seret(e.relative / kini.k)
	elif e is InputEventMouseButton and e.pressed and e.button_index in [MOUSE_BUTTON_WHEEL_UP, MOUSE_BUTTON_WHEEL_DOWN]:
		kini.seret(Vector2(0, 90 if e.button_index == MOUSE_BUTTON_WHEEL_UP else -90))


func sedang_ditekan() -> bool: return _tekan


func _notification(w: int) -> void:
	if w == NOTIFICATION_WM_GO_BACK_REQUEST and not sibuk: kini.kembali()
