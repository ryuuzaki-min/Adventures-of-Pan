# Menguji rakitan web di Chrome dengan sentuhan: python3 alat/uji_web.py [folder]
import sys,subprocess,time
from playwright.sync_api import sync_playwright
A=sys.argv[1] if len(sys.argv)>1 else 'hasil/web'
sv=subprocess.Popen([sys.executable,'-m','http.server','8123','-d',A],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL);time.sleep(1)
try:
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist'])
        c=b.new_context(viewport={'width':600,'height':900},device_scale_factor=1,has_touch=True,is_mobile=True);pg=c.new_page();L=[]
        pg.on('console',lambda m:L.append(m.type+': '+m.text[:200]));pg.on('pageerror',lambda e:L.append('GALAT '+str(e)[:300]))
        pg.add_init_script("""window.UC=[];const V=[{lang:'id-ID',name:'Uji',voiceURI:'uji-id',localService:true,default:true}];speechSynthesis.getVoices=()=>V;speechSynthesis.speak=u=>UC.push(u.text+' ['+u.lang+']');Object.defineProperty(SpeechSynthesisUtterance.prototype,'voice',{set(){},get(){return null}})""")
        siap=lambda ms:pg.wait_for_function('window.kampung',timeout=ms)
        t=time.time();pg.goto('http://localhost:8123/');siap(180000);print('terbuka %.1f dtk'%(time.time()-t));pg.wait_for_timeout(3000);pg.screenshot(path='/tmp/kg/w1.png')
        k=600/1080;pg.touchscreen.tap(236*k,800*k);pg.wait_for_timeout(6500);pg.screenshot(path='/tmp/kg/w2.png')
        pg.touchscreen.tap(180,250);pg.wait_for_timeout(3500);pg.screenshot(path='/tmp/kg/w3.png')
        print('narasi',pg.evaluate('UC'))
        pg.reload();siap(180000);pg.wait_for_function("navigator.serviceWorker.controller",timeout=90000);pg.wait_for_timeout(2500)
        print('simpanan',pg.evaluate("caches.keys().then(async k=>{const o=[];for(const n of k)o.push([n,(await (await caches.open(n)).keys()).map(r=>r.url.split('/').pop())]);return o})"))
        sv.kill();sv.wait();pg.reload();siap(120000);pg.wait_for_timeout(2000);pg.screenshot(path='/tmp/kg/w4.png');print('tanpa internet: terbuka')
        print([l for l in L if 'GALAT' in l or l.startswith('error')][:8]);b.close()
finally:sv.kill()
