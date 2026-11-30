D=/tmp/q60-homepod-run
mkdir -p "$D"
mkdir "$D/lock" || exit 1
rm -f "$D/stop" "$D/audio"
cleanup() {
 touch "$D/stop"
 for child in "$capture" "$monitor"; do test -n "$child" && kill "$child" 2>/dev/null;done
 rm -f "$D/audio"
 rmdir "$D/lock" 2>/dev/null
}
trap cleanup EXIT
trap 'touch "$D/stop"' TERM INT
mkfifo -m 600 "$D/audio"
echo 50 >"$D/volume"
base=$(amixer cget numid=29 | sed -n 's/.*: values=//p')
case "$base" in ''|*[!0-9]*) exit 2;; esac
arecord -q -D hw:0,5 -f S16_LE -r48000 -c2 --period-size=256 --buffer-size=1024 -t raw - >"$D/audio" 2>"$D/capture.log" &
capture=$!
(
hp=50
tvmute=0
hpmute=0
previous=$(amixer cget numid=29 | sed -n 's/.*: values=//p')
while test ! -f "$D/stop";do
 if test -f "$D/open-panel";then
  rm -f "$D/open-panel"
  app_launcher -u 5001 -t org.tizen.menu >/dev/null 2>&1
  echo 1 >"$D/show-panel"
  app_launcher -u 5001 -s FreeMyTVio.FreeMyTV >/dev/null 2>&1
 fi
 gain=$(amixer cget numid=29 | sed -n 's/.*: values=//p')
 case "$gain:$previous" in *[!0-9:]*|:*) sleep 1;continue;; esac
 hp=$((hp+(gain-previous)*2))
 for field in tv hp tvmute hpmute;do
  request="$D/request-$field"
  if test -f "$request";then
   value=$(cat "$request");rm -f "$request"
   case "$value" in ''|*[!0-9]*) continue;; esac
   case "$field" in
    tv) if test "$value" -le 100;then amixer cset numid=29 "$value" >/dev/null;gain=$value;fi;;
    hp) test "$value" -le 70 && hp=$value;;
    tvmute) test "$value" -le 1 && tvmute=$value;;
    hpmute) test "$value" -le 1 && hpmute=$value;;
   esac
  fi
 done
 previous=$gain
 test "$hp" -gt 70 && hp=70
 test "$hp" -lt 0 && hp=0
 muted=$(vconftool get file/private/sound/volume/MasterMuteOn | sed -n 's/.*value = \([01]\).*/\1/p')
 if test "$tvmute" = 1;then amixer cset numid=30 on >/dev/null;else amixer cset numid=30 off >/dev/null;fi
 level=$hp
 if test "$muted" = 1 || test "$hpmute" = 1;then level=0;fi
 echo "$level" >"$D/volume.new";mv "$D/volume.new" "$D/volume"
 printf '{"tv":%s,"hp":%s,"tvmute":%s,"hpmute":%s}\n' "$gain" "$hp" "$tvmute" "$hpmute" >"$D/state.new"
 mv "$D/state.new" "$D/state"
 sleep 1
done
amixer cset numid=30 off >/dev/null

) &
monitor=$!
Q60_AIRPLAY_SECONDS=0 Q60_AIRPLAY_LATENCY_MS=150 Q60_AIRPLAY_STOP_FILE="$D/stop" Q60_AIRPLAY_VOLUME_FILE="$D/volume" Q60_AIRPLAY_LOG="$D/sender.log" /usr/bin/dotnet-launcher /opt/usr/share/tvroot/airplay/TvAirplay.dll ${HOMEPOD_IP:?Set HOMEPOD_IP} --live48 "$D/audio" >"$D/launch.log" 2>&1 &
sender=$!
echo "$sender" >"$D/sender.pid"
wait "$sender"
