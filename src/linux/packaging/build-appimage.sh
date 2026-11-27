#!/bin/sh
# DVVdownloader Linux AppImage'ını üretir. Linux'ta (ya da WSL'de) depo kökünden çalıştırılır:
#   sh src/linux/packaging/build-appimage.sh
# Gerekenler:
#   - .NET 10 SDK (dotnet), ya da önceden yayınlanmış çıktı: PUBLISH_DIR=<klasör>
#   - src/linux/tools/ içinde yt-dlp, ffmpeg, ffprobe (Linux x64 ikilileri; bkz. src/linux/tools/README.md)
#   - appimagetool (PATH'te ya da APPIMAGETOOL=<yol>)
set -eu

ROOT="$(cd "$(dirname "$0")/../../.." && pwd)"
PKG="$ROOT/src/linux/packaging"
TOOLS="$ROOT/src/linux/tools"
OUT="$ROOT/dist/linux"
APPDIR="$OUT/DVVdownloader.AppDir"
APPIMAGETOOL="${APPIMAGETOOL:-appimagetool}"

for t in yt-dlp ffmpeg ffprobe; do
    [ -f "$TOOLS/$t" ] || { echo "Eksik: $TOOLS/$t" >&2; exit 1; }
done

if [ -z "${PUBLISH_DIR:-}" ]; then
    PUBLISH_DIR="$OUT/publish"
    dotnet publish "$ROOT/src/linux/DVVdownloader.Linux/DVVdownloader.Linux.csproj" -c Release -r linux-x64 \
        --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$PUBLISH_DIR"
fi

rm -rf "$APPDIR"
mkdir -p "$APPDIR/usr/bin/tools"
cp "$PUBLISH_DIR/DVVdownloader" "$APPDIR/usr/bin/"
cp "$TOOLS/yt-dlp" "$TOOLS/ffmpeg" "$TOOLS/ffprobe" "$APPDIR/usr/bin/tools/"
cp "$ROOT/LICENSE" "$APPDIR/usr/bin/"
# Uygulamaya gömülü Noto Emoji yazı tipinin lisansı
cp "$ROOT/src/linux/DVVdownloader.Linux/Assets/Fonts/OFL.txt" "$APPDIR/usr/bin/NotoEmoji-OFL.txt"
chmod +x "$APPDIR/usr/bin/DVVdownloader" "$APPDIR/usr/bin/tools/"*

cp "$PKG/AppRun" "$APPDIR/AppRun"
chmod +x "$APPDIR/AppRun"
cp "$PKG/dvvdownloader.desktop" "$APPDIR/"
cp "$ROOT/src/windows/DVVdownloader/Assets/logo.png" "$APPDIR/dvvdownloader.png"

VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$ROOT/src/linux/DVVdownloader.Linux/DVVdownloader.Linux.csproj")"
ARCH=x86_64 VERSION="$VERSION" "$APPIMAGETOOL" "$APPDIR" "$OUT/DVVdownloader-$VERSION-x86_64.AppImage"
echo "Hazır: $OUT/DVVdownloader-$VERSION-x86_64.AppImage"
