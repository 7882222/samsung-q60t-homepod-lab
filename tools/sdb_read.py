import os, socket, struct, sys, json

HOST = os.environ['TV_IP']

def send(s, cmd, a=0, b=0, data=b''):
    n = int.from_bytes(cmd.encode(), 'little')
    s.sendall(struct.pack('<6I', n,a,b,len(data),sum(data)&0xffffffff,n^0xffffffff)+data)

def exact(s,n):
    buf=b''
    while len(buf)<n:
        x=s.recv(n-len(buf))
        if not x: raise EOFError('TV closed connection')
        buf+=x
    return buf

def recv(s):
    c,a,b,n,check,magic=struct.unpack('<6I',exact(s,24))
    if n>1048576 or magic != c^0xffffffff: raise ValueError('Invalid SDB frame')
    data=exact(s,n)
    return c.to_bytes(4,'little').decode(),a,b,data

def stream(s, name, local):
    send(s,'OPEN',local,0,name.encode()+b'\0')
    out=bytearray()
    for _ in range(512):
        c,a,b,d=recv(s)
        if c=='WRTE':
            out.extend(d);send(s,'OKAY',local,a)
        elif c=='CLSE':
            send(s,'CLSE',local,a);return out.decode(errors='replace')
        elif c not in ('OKAY',):
            print('Unexpected frame',c, file=sys.stderr)
    raise RuntimeError('Frame limit')

if __name__=='__main__':
    allowed={'apps':'shell:0 vd_applist', 'capability':'capability:',
             'identity':'shell:0 id', 'release':'shell:0 cat /etc/info.ini',
             'version':'shell:0 cat /etc/version', 'space':'shell:0 df -k',
             'processes':'shell:0 ps'}
    key=sys.argv[1] if len(sys.argv)>1 else 'capability'
    with socket.create_connection((HOST,26101),5) as s:
        s.settimeout(10)
        send(s,'CNXN',0x00100000,0x00040000,b'host::\0')
        c,a,b,d=recv(s)
        print('Handshake:',c,d.decode(errors='replace'))
        if c!='CNXN':raise RuntimeError('Handshake not accepted')
        print('Capabilities:',stream(s,'capability:',1))
        if key!='capability':print('Result:',stream(s,allowed[key],2))
