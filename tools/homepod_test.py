import os, asyncio, json, sys
from pathlib import Path
import pyatv
from pyatv.const import Protocol

async def main():
    configs=await pyatv.scan(asyncio.get_running_loop(),hosts=[os.environ['HOMEPOD_IP']],protocol={Protocol.RAOP},timeout=5)
    print(json.dumps([{'name':c.name,'address':str(c.address),'services':[{'protocol':s.protocol.name,'port':s.port,'pairing':s.pairing.name,'enabled':s.enabled} for s in c.services]} for c in configs],ensure_ascii=False),flush=True)
    if len(configs)!=1:raise RuntimeError('HomePod not uniquely identified')
    if '--play' not in sys.argv:return
    device=await pyatv.connect(configs[0],asyncio.get_running_loop())
    try:
        await asyncio.wait_for(device.stream.stream_file(str(Path('work/youtube-direct.wav').resolve())),timeout=25)
        print('AirPlay stream completed',flush=True)
    finally:
        tasks=device.close()
        if tasks:await asyncio.gather(*tasks,return_exceptions=True)

asyncio.run(main())
