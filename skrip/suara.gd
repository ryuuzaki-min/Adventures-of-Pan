extends Node
## Narasi memakai suara Bahasa Indonesia dari perangkat; efek suara dibuat lewat kode.

const R := 44100
var efek := {}
var _pemutar: Array[AudioStreamPlayer] = []
var _musik := AudioStreamPlayer.new()
var terakhir := ""


func _ready() -> void:
	efek = {
		"ketuk": _nada([660.0], 0.07, 0.16), "betul": _nada([523.0, 659.0, 784.0], 0.11, 0.2),
		"salah": _nada([330.0, 294.0], 0.13, 0.12), "menang": _nada([523.0, 659.0, 784.0, 1047.0], 0.15, 0.22),
	}
	for i in 4:
		var p := AudioStreamPlayer.new()
		add_child(p)
		_pemutar.append(p)
	var m: AudioStreamMP3 = load("res://aset/suara/musik.mp3")
	m.loop = true
	_musik.stream = m
	_musik.volume_db = -19
	add_child(_musik)
	_musik.play()


func _nada(f: Array, lama: float, keras: float) -> AudioStreamWAV:
	var n := int(R * lama)
	var ekor := int(R * 0.2)
	var d := PackedFloat32Array()
	d.resize(n * f.size() + ekor)
	for i in f.size():
		for j in range(0, n + ekor):
			var t := float(j) / R
			var a := minf(1.0, t * 180) * exp(-t * 11) * keras
			d[i * n + j] += (sin(TAU * f[i] * t) + 0.3 * sin(2 * TAU * f[i] * t)) * a
	var b := PackedByteArray()
	b.resize(d.size() * 2)
	for i in d.size():
		b.encode_s16(i * 2, int(clampf(d[i], -1, 1) * 32000))
	var w := AudioStreamWAV.new()
	w.format = AudioStreamWAV.FORMAT_16_BITS
	w.mix_rate = R
	w.data = b
	return w


func bunyi(n: String) -> void:
	for p in _pemutar:
		if not p.playing:
			p.stream = efek[n]
			p.play()
			return


func ucap(s: String) -> void:
	terakhir = s
	if not DisplayServer.has_feature(DisplayServer.FEATURE_TEXT_TO_SPEECH):
		return
	var v := DisplayServer.tts_get_voices_for_language("id")
	if v.is_empty():
		v = DisplayServer.tts_get_voices_for_language("in")
	# Tanpa suara Indonesia, narasi diam supaya tidak dibaca dengan logat asing.
	if v.is_empty():
		return
	DisplayServer.tts_stop()
	DisplayServer.tts_speak(s, v[0], 90, 1.0, 0.92)


func diam() -> void:
	if DisplayServer.has_feature(DisplayServer.FEATURE_TEXT_TO_SPEECH):
		DisplayServer.tts_stop()


func _notification(w: int) -> void:
	if w == NOTIFICATION_APPLICATION_PAUSED:
		diam()
		_musik.stream_paused = true
	elif w == NOTIFICATION_APPLICATION_RESUMED:
		_musik.stream_paused = false
