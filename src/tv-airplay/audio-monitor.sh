hp=50
tvmute=0
hpmute=0
previous=$(amixer cget numid=29 | sed -n 's/.*: values=//p')
while test ! -f "$D/stop";do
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
