#!/bin/bash
# Memasang Godot 4.7.2 resmi beserta templat ekspornya. Berkasnya dicocokkan dengan sidik jari yang sudah diperiksa.
set -e; V=4.7.2; B=https://github.com/godotengine/godot/releases/download/$V-stable; cd "$(mktemp -d)"
curl -sSLf -o g.zip $B/Godot_v$V-stable_linux.x86_64.zip; curl -sSLf -o t.tpz $B/Godot_v$V-stable_export_templates.tpz
echo "9aa00f7a605200940bce3027a567b782f49bd8e940dd06ae9e987bd65aee1b1467edd56ed84fcdcbdd44354bf613bdbb4e5d2913e925850368e150c59ed54c65  g.zip
ca4d71c4d7b81dfc15d1a98baa07534aa95b03fdda78a0075b06672e1648d2e5f40980c9adc28d23e1b92e732ee7bf3461997aa804af74ec2fcd7a93ccb84079  t.tpz" | sha512sum -c -
unzip -q g.zip; sudo install Godot_v$V-stable_linux.x86_64 /usr/local/bin/godot
T=~/.local/share/godot/export_templates/$V.stable; mkdir -p $T; unzip -q t.tpz; cp templates/{version.txt,web_nothreads_release.zip,web_nothreads_debug.zip,android_*} $T/; godot --headless --version
