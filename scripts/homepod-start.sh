# Reference boot fragment, not an installer.
printf System::Privileged >/proc/self/attr/current 2>/dev/null || true
for attempt in $(seq 1 60);do
 systemctl is-active vdtizen-bootseq-idle.target >/dev/null 2>&1 && break
 sleep 2
done
sleep 35
sh -c "$(cat /opt/usr/share/tvroot/airplay/supervise)"
