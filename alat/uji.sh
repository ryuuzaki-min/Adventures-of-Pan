#!/bin/bash
# bash alat/uji.sh "hp 2" "tab 4" ...
cd "$(dirname "$0")/.."; mkdir -p /tmp/kg
for x in "$@"; do timeout ${T:-130} xvfb-run -a -s "-screen 0 1400x1300x24" godot --path . --rendering-driver opengl3 --audio-driver Dummy res://alat/uji.tscn -- $x > "/tmp/kg/log-$x.txt" 2>&1; echo "== $x ($?)"; grep -E "GAGAL|KELUAR|SELESAI|SCRIPT|ERROR|at:" "/tmp/kg/log-$x.txt" | grep -v gl_manager | sort | uniq -c | head -${H:-12}; done
