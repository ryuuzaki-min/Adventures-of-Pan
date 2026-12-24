#!/bin/bash
# Merakit APK. Perlu Android SDK, Java 17, dan KUNCI (jalur keystore), KEYSTORE_PASSWORD, KEY_ALIAS, KEY_PASSWORD.
set -e; cd "$(dirname "$0")/.."; mkdir -p hasil; touch hasil/.gdignore
T=$(mktemp -d)
keytool -genkeypair -keystore $T/uji.jks -storepass android -keypass android -alias uji -dname CN=Uji -keyalg RSA -validity 9000 2>/dev/null
# Godot memakai satu kata sandi untuk kunci dan wadahnya.
keytool -importkeystore -srckeystore "$KUNCI" -srcstorepass:env KEYSTORE_PASSWORD -srcalias "$KEY_ALIAS" -srckeypass:env KEY_PASSWORD -destkeystore $T/rilis.p12 -deststoretype PKCS12 -deststorepass:env KEYSTORE_PASSWORD 2>/dev/null
mkdir -p ~/.config/godot
for f in editor_settings-4.tres editor_settings-4.7.tres; do printf '[gd_resource type="EditorSettings" format=3]\n\n[resource]\nexport/android/java_sdk_path = "%s"\nexport/android/android_sdk_path = "%s"\nexport/android/debug_keystore = "%s"\nexport/android/debug_keystore_user = "uji"\nexport/android/debug_keystore_pass = "android"\n' "$JAVA_HOME" "$ANDROID_HOME" "$T/uji.jks" > ~/.config/godot/$f; done
export GODOT_ANDROID_KEYSTORE_RELEASE_PATH=$T/rilis.p12 GODOT_ANDROID_KEYSTORE_RELEASE_USER="$KEY_ALIAS" GODOT_ANDROID_KEYSTORE_RELEASE_PASSWORD="$KEYSTORE_PASSWORD"
# Templat Gradle dipasang supaya manifes bisa ditambah izin melihat mesin suara (TTS) di Android 11 ke atas.
mkdir -p android/build; unzip -qo ~/.local/share/godot/export_templates/4.7.2.stable/android_source.zip -d android/build; echo 4.7.2.stable > android/.build_version; touch android/build/.gdignore
python3 - <<'P'
f='android/build/src/main/AndroidManifest.xml';s=open(f).read()
s=s.replace('</manifest>','    <queries>\n        <intent>\n            <action android:name="android.intent.action.TTS_SERVICE" />\n        </intent>\n    </queries>\n    <uses-permission android:name="android.permission.INTERNET" tools:node="remove" />\n    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" tools:node="remove" />\n\n</manifest>');open(f,'w').write(s)
P
cp export_presets.cfg $T/p.cfg; sed -i 's#gradle_build/use_gradle_build=false#gradle_build/use_gradle_build=true#' export_presets.cfg
godot --headless --import >/dev/null 2>&1 || true
godot --headless --verbose --export-release Android hasil/kampung-panpan.apk > hasil/apk.log 2>&1 || true
cp $T/p.cfg export_presets.cfg
grep -E "ERROR|error:|FAILED|BUILD|What went wrong" -A2 hasil/apk.log | head -40
test -s hasil/kampung-panpan.apk
BT=$(ls -d "$ANDROID_HOME"/build-tools/* | sort -V | tail -1); "$BT/apksigner" verify --print-certs hasil/kampung-panpan.apk | grep -i "SHA-256" | head -1
echo "Izin:"; "$BT/aapt2" dump permissions hasil/kampung-panpan.apk; "$BT/aapt2" dump badging hasil/kampung-panpan.apk | grep -E "^package|sdkVersion|native-code"; ls -la hasil/*.apk
