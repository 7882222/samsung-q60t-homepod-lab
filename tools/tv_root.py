"""Submit a bounded job to the installed local root agent; no network listener on TV."""
import base64,re,secrets,shlex
from bounded_audio import run

def root_job(label,script):
    if not re.fullmatch(r'[a-z0-9-]{1,48}',label):raise ValueError('Invalid label')
    name=label+'-'+secrets.token_hex(4)
    folder='/opt/usr/share/tvroot/cmd'
    encoded=base64.b64encode(script.encode()).decode()
    body=f'''test -f /opt/usr/share/tvroot/enable || exit 10
printf %s {shlex.quote(encoded)} | base64 -d >{folder}/in/.{name}.tmp
mv {folder}/in/.{name}.tmp {folder}/in/{name}.sh
for q60_poll in 1 2 3 4 5 6; do
    test -f {folder}/out/{name}.done && break
    sleep 1
done
cat {folder}/out/{name}.txt {folder}/out/{name}.done
'''
    return run('root-'+label,body)
