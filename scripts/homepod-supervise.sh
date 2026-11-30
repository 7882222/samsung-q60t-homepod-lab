# Reference supervisor for the already configured laboratory TV.
# Requires HOMEPOD_IP in the environment and the root boot agent described in docs.
printf System::Privileged >/proc/self/attr/current 2>/dev/null || true
mkdir /tmp/q60-homepod-supervisor.lock || exit 0
trap 'rmdir /tmp/q60-homepod-supervisor.lock' EXIT
while test ! -f /opt/usr/share/tvroot/airplay/disabled;do
 sh -c "$(cat /opt/usr/share/tvroot/airplay/run)" </dev/null >>/tmp/q60-homepod-boot.log 2>&1
 sleep 5
done
