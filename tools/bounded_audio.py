"""One-use TV script delivery with a TV-side process watchdog."""
import contextlib, http.server, io, secrets, sys, threading, time
from pathlib import Path
from system_probe import probe,HOST_PC
from sdb_read import HOST

WATCHDOG=r'''
bounded() {
    "$@" &
    capture_pid=$!
    (sleep 3; kill -TERM "$capture_pid" 2>/dev/null; sleep 1; kill -KILL "$capture_pid" 2>/dev/null) 3>&- >/dev/null 2>&1 &
    guard_pid=$!
    wait "$capture_pid"
    capture_rc=$?
    kill "$guard_pid" 2>/dev/null
    wait "$guard_pid" 2>/dev/null
    printf 'WATCHDOG_RESULT=%s\n' "$capture_rc" >&2
}
'''

def run(label, body):
    token=secrets.token_hex(16)
    payload=(WATCHDOG+'\n'+body).encode()
    class Handler(http.server.BaseHTTPRequestHandler):
        def do_GET(self):
            if self.client_address[0]!=HOST or self.path!='/'+token:
                self.send_error(403);return
            self.send_response(200);self.send_header('Content-Length',str(len(payload)))
            self.end_headers();self.wfile.write(payload)
        def log_message(self,*args):pass
    with http.server.ThreadingHTTPServer((HOST_PC,0),Handler) as server:
        thread=threading.Thread(target=server.serve_forever,daemon=True);thread.start()
        try:
            with contextlib.redirect_stdout(io.StringIO()):
                probe(label,f'curl -fsS http://{HOST_PC}:{server.server_port}/{token}|bash')
        finally:server.shutdown();thread.join(2)
    return Path('work/probe-'+label+'.txt').read_text()

if __name__=='__main__':
    if sys.argv[1]=='selftest':
        start=time.monotonic()
        result=run('watchdog-selftest','bounded sleep 20;echo WATCHDOG_COMPLETED')
        print(result);elapsed=time.monotonic()-start;print('Elapsed:',round(elapsed,2))
        if 'WATCHDOG_COMPLETED' not in result or not 2<elapsed<7:raise RuntimeError('Watchdog failed')
    elif sys.argv[1]=='capture':
        import array,base64,json,math,re
        for dev in [5,6,7]:
            body=f'''file=/tmp/q60-audio-$$.pcm
trap 'rm -f "$file"' EXIT
bounded arecord -q -D hw:0,{dev} -f S16_LE -r48000 -c2 -d1 -t raw "$file"
wc -c "$file"
base64 "$file"
'''
            result=run('bounded-capture-'+str(dev),body)
            lines=result.splitlines()
            encoded=''.join(x for x in lines if re.fullmatch(r'[A-Za-z0-9+/]{20,}={0,2}',x))
            data=base64.b64decode(encoded) if encoded else b''
            samples=array.array('h');samples.frombytes(data[:len(data)//2*2])
            print(json.dumps({'device':dev,'bytes':len(data),'peak':max(map(abs,samples),default=0),
                'rms':round(math.sqrt(sum(x*x for x in samples)/len(samples)),2) if samples else 0,
                'messages':[x for x in lines if not re.fullmatch(r'[A-Za-z0-9+/]{20,}={0,2}',x)][:20]}))
