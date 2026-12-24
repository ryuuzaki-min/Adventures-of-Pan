class_name Isi
## Soal permainan rumah Bahasa. Permainan lain memakai kerangka Kuis yang sama.
## Soal: {kunci, tanya, ucap, jawab, pilih: [{nama, benar, gambarkan(induk, z)}]}

const BENDA := [
	["Kucing", "h-kucing", "h"], ["Anjing", "h-anjing", "h"], ["Ayam", "h-ayam", "h"], ["Bebek", "h-bebek", "h"], ["Sapi", "h-sapi", "h"],
	["Gajah", "h-gajah", "h"], ["Kelinci", "h-kelinci", "h"], ["Kuda", "h-kuda", "h"], ["Monyet", "h-monyet", "h"], ["Panda", "h-panda", "h"], ["Katak", "h-katak", "h"],
	["Apel", "k-apel", "b"], ["Pisang", "k-pisang", "b"], ["Jeruk", "k-jeruk", "b"], ["Semangka", "k-semangka", "b"],
	["Mobil", "k-mobil", "v"], ["Bus", "k-bus", "v"], ["Sepeda", "k-sepeda", "v"], ["Perahu", "k-perahu", "v"],
	["Buku", "b-buku", "d"], ["Bantal", "b-bantal", "d"], ["Gelas", "b-gelas", "d"], ["Bola", "b-bola-pantai", "d"],
]


static func bahasa() -> Array:
	return [
		{"id": "dengar", "nama": "Dengar dan Tunjuk", "gambar": "h-kucing", "kandang": true, "buat": dengar},
		{"id": "lawan", "nama": "Lawan Kata", "gambar": "r-buku-terbuka", "kandang": false, "buat": lawan},
		{"id": "dimana", "nama": "Di Mana Kucing?", "gambar": "kotak-tutup", "kandang": false, "buat": di_mana},
	]


static func _satu(n: String, u := 230.0) -> Callable:
	return func(g: Node, z: int) -> void: B.muat(n, g, 0, 0, u, z)


static func dengar(kecil: bool) -> Dictionary:
	var L := BENDA.duplicate()
	L.shuffle()
	var a: Array = L[0]
	var P := [{"nama": a[0], "benar": true, "gambarkan": _satu(a[1])}]
	# Umur 2-3: dua pilihan yang kelompoknya berbeda, supaya jelas bedanya.
	for q: Array in L.slice(1):
		if P.size() >= (2 if kecil else 4): break
		if not kecil or q[2] != a[2]: P.append({"nama": q[0], "benar": false, "gambarkan": _satu(q[1])})
	P.shuffle()
	var n: String = a[0].to_lower()
	return {"kunci": n, "tanya": "Mana %s?" % n, "ucap": "%s. Mana %s?" % [a[0], n], "jawab": "Betul! Ini %s." % n, "pilih": P}


static func _banyak(n: int) -> Callable:
	return func(g: Node, z: int) -> void:
		for i in n: B.buat("k-apel", g, 0.0 if n == 1 else (i % 3 - 1) * 84.0, -60.0 if n == 1 else -(i / 3) * 90.0 - 20, 84, z + i)


static func lawan(kecil: bool) -> Dictionary:
	var L := [
		["besar", _satu("h-gajah", 240), "kecil", _satu("h-gajah", 105)],
		["terbuka", _satu("r-buku-terbuka"), "tertutup", _satu("r-buku-tertutup")],
		["berantakan", _satu("r-selimut-berantakan"), "rapi", _satu("r-selimut-terlipat")],
		["banyak", _banyak(6), "sedikit", _banyak(1)],
	]
	var q: Array = L.pick_random()
	var s := randi() % 2
	var a: String = q[s * 2]
	var b: String = q[2 - s * 2]
	var P := [{"nama": a, "benar": true, "gambarkan": q[s * 2 + 1]}, {"nama": b, "benar": false, "gambarkan": q[3 - s * 2]}]
	P.shuffle()
	if kecil: return {"kunci": a, "tanya": "Mana yang %s?" % a, "ucap": "Mana yang %s?" % a, "jawab": "Betul! Yang ini %s, yang itu %s." % [a, b], "pilih": P}
	return {"kunci": a, "tanya": "Lawan kata %s?" % b, "ucap": "Mana lawan kata %s?" % b, "jawab": "Betul! Lawan kata %s adalah %s." % [b, a], "pilih": P}


static func _adegan(h: String, t: String, p: String) -> Callable:
	return func(g: Node, z: int) -> void:
		var sm := p == "samping"
		if t == "meja":
			B.buat("meja", g, -58 if sm else 0, 0, 190 if sm else 260, z + 2)
			match p:
				"atas": B.buat(h, g, 0, -136, 128, z + 3)
				"bawah": B.buat(h, g, 0, 0, 108, z + 1)
				_: B.buat(h, g, 100, 0, 116, z + 3)
		elif p == "dalam":
			B.buat("kotak-belakang", g, 0, -118, 200, z)
			B.buat(h, g, 0, -72, 140, z + 1)
			B.buat("kotak-depan", g, 0, 0, 200, z + 2)
		else:
			B.buat("kotak-tutup", g, -60 if sm else 0, 0, 155, z)
			B.buat(h, g, 88 if sm else 0, 0 if sm else -114, 116 if sm else 126, z + 1)


static func di_mana(kecil: bool) -> Dictionary:
	var h: String = ["Kucing", "Bebek", "Kelinci", "Anjing"].pick_random()
	var A := [["meja", "atas"], ["meja", "bawah"], ["kotak", "dalam"], ["kotak", "atas"]]
	if not kecil: A.append_array([["meja", "samping"], ["kotak", "samping"]])
	A.shuffle()
	var a: Array = A[0]
	var P := []
	for q: Array in A:
		if P.size() >= (2 if kecil else 4): break
		if P.is_empty() or not kecil or q[0] == a[0]:
			P.append({"nama": "%s di %s %s" % [h, q[1], q[0]], "benar": q == a, "gambarkan": _adegan("h-" + h.to_lower(), q[0], q[1])})
	P.shuffle()
	var s := "%s di %s %s" % [h, a[1], a[0]]
	return {"kunci": s, "tanya": s + ". Yang mana?", "ucap": s + ". Yang mana?", "jawab": "Betul! %s." % s, "pilih": P}
