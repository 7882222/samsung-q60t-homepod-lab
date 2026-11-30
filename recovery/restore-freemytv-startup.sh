#!/bin/sh
# Run through the installed root agent. Restores the root boot hook before Free My TV autostart.
set -e
D=/opt/usr/share/tvroot
test -f "$D/boot.before-freemytv"
test "$(sha256sum "$D/boot.before-freemytv" | cut -d" " -f1)" = 0a3f818fcd26d3e2c2d3658d3b394b39f62503b1fe975f5424cd20ed7b5c94c8
cp "$D/boot.before-freemytv" "$D/boot.restore"
chmod 755 "$D/boot.restore"
mv "$D/boot.restore" "$D/boot"
