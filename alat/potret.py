# Memotret rakitan web: python3 alat/potret.py <folder rakitan> <folder keluaran>
import sys,os,subprocess,time
from playwright.sync_api import sync_playwright
A,O=sys.argv[1:3];os.makedirs(O,exist_ok=True)
s=subprocess.Popen([sys.executable,'-m','http.server','8099','-d',A],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL);time.sleep(1)
try:
    with sync_playwright() as p:
        b=p.chromium.launch(args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist'])
        for n,W,H in(('hp',390,844),('tab',800,1280),('mendatar',1280,800)):
            pg=b.new_page(viewport={'width':W,'height':H});L=[];pg.on('console',lambda m:L.append(m.type+': '+m.text[:400]));pg.on('pageerror',lambda e:L.append('GALAT: '+str(e)[:400]))
            pg.goto('http://localhost:8099/');pg.wait_for_function('window.kampung',timeout=240000);pg.wait_for_timeout(6000);pg.screenshot(path=f'{O}/{n}-1-kampung.png')
            # Bahasa ada di dekat atas; tokoh mulai di depannya.
            k=W/1080 if W<H else H/1160;x0=W/2+(236-540)*k
            pg.mouse.click(x0,H/2+(800-746)*k if W<H else H/2+30);pg.wait_for_timeout(6500);pg.screenshot(path=f'{O}/{n}-2.png')
            pg.mouse.click(W/2-(250*k if W<H else 480*H/1080),H/2-(250*k if W<H else 60));pg.wait_for_timeout(4500);pg.screenshot(path=f'{O}/{n}-3.png')
            open(f'{O}/{n}-konsol.txt','w').write('\n'.join(L));pg.close()
        b.close()
finally:s.kill()
