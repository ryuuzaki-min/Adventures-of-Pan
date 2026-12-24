#!/bin/bash
# Merakit versi web ke hasil/web (perlu Godot 4.7.2 dan templat ekspornya): bash rakit.sh
set -e; cd "$(dirname "$0")"; mkdir -p hasil/web; touch hasil/.gdignore
V=$(grep -oP 'config/version="\K[^"]+' project.godot)
godot --headless --import >/dev/null 2>&1; godot --headless --export-release Web hasil/web/index.html
python3 - "$V" <<'P'
import sys,os,json,hashlib
W='hasil/web/';F=['index.js','index.pck','index.wasm','index.icon.png','index.png','index.apple-touch-icon.png','index.audio.worklet.js','index.audio.position.worklet.js','kampung.webmanifest']
for f in os.listdir(W):
    if f not in F+['index.html','sw.js']:os.remove(W+f)
json.dump({'name':'Kampung Panpan','short_name':'Kampung','start_url':'./','scope':'./','display':'fullscreen','background_color':'#CDEBFA','theme_color':'#CDEBFA','lang':'id','icons':[{'src':'index.icon.png','sizes':'512x512','type':'image/png'}]},open(W+'kampung.webmanifest','w'))
h=hashlib.sha256(b''.join(open(W+f,'rb').read() for f in F+['index.html'])).hexdigest()[:8]
open(W+'sw.js','w').write(open('alat/sw.js').read().replace('__VERSI__',sys.argv[1]+'-'+h).replace('__DAFTAR__',json.dumps(['./']+F)))
print('web',sys.argv[1],h,sum(os.path.getsize(W+f) for f in os.listdir(W))//1048576,'MB')
P
