class_name Kupu
extends Node2D
## Kupu-kupu yang terbang pelan di sekitar satu titik.

var asal := Vector2.ZERO
var warna := Color("#F59AC0")
var _t := randf() * 50


func _process(d: float) -> void:
	_t += d
	var p := asal + Vector2(sin(_t * 0.5) * 130 + sin(_t * 1.3) * 30, cos(_t * 0.7) * 70 + sin(_t * 2.1) * 12)
	rotation = clampf((p.x - position.x) * 0.06, -0.5, 0.5)
	position = p
	queue_redraw()


func _draw() -> void:
	var s := 0.35 + 0.65 * absf(sin(_t * 9))
	for a: float in [-1.0, 1.0]:
		draw_set_transform(Vector2.ZERO, 0, Vector2(a * s, 1))
		draw_circle(Vector2(11, -8), 11, B.TINTA, true, -1, true)
		draw_circle(Vector2(9, 7), 8.5, B.TINTA, true, -1, true)
		draw_circle(Vector2(11, -8), 8, warna, true, -1, true)
		draw_circle(Vector2(9, 7), 5.5, warna.lightened(0.35), true, -1, true)
	draw_set_transform(Vector2.ZERO)
	draw_line(Vector2(0, -11), Vector2(0, 11), B.TINTA, 4.5, true)
