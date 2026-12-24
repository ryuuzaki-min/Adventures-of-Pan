extends Node
## Simpanan kecil di perangkat: umur dan bintang.

const BERKAS := "user://simpan.cfg"
var c := ConfigFile.new()


func _ready() -> void:
	c.load(BERKAS)


func ambil(k: String, bawaan: Variant) -> Variant:
	return c.get_value("main", k, bawaan)


func taruh(k: String, v: Variant) -> void:
	c.set_value("main", k, v)
	c.save(BERKAS)
