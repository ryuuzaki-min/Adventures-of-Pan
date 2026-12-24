# Menyusun pratinjau dari aset dan tata letak yang sama dengan yang dipakai Unity.
import json,os
from playwright.sync_api import sync_playwright
A=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));G='file://'+A+'/Assets/Resources/Gambar/';J=json.load(open(A+'/Assets/Resources/Data/kampung.json'))
F="<style>@font-face{font-family:B;src:url(file:///home/claude/kerja/www/fonts/baloo-2-latin-700-normal.woff2)}*{margin:0}body{background:#EEEAF6;font-family:B;color:#4A3B52}.f{position:absolute;overflow:hidden;border-radius:40px;border:8px solid #4A3B52;background:#fff}.w{position:absolute;transform-origin:0 0}.w>*{position:absolute}img{display:block}.t{transform:translate(-50%,-50%);white-space:nowrap;text-align:center}</style>"
im=lambda n,x,y,w=None,ax=.5,ay=1,s=1,ex='':f'<img src="{G}{n}.png" style="left:{x}px;top:{y}px;{f"width:{w}px;" if w else ""}transform-origin:{ax*100}% {ay*100}%;transform:translate(-{ax*100}%,-{ay*100}%) scale({s}) {ex}">'
tx=lambda t,x,y,s,c='#4A3B52':f'<div class=t style="left:{x}px;top:{y}px;font-size:{s}px;color:{c}">{t}</div>'
def desa():
    h=f'<img src="{G}latar.png" style="left:-660px;top:0;width:2400px;height:{J["tinggi"]}px">'+im('awan',220,330,260)+im('awan',760,420,190)+im('papan',570,560,330)+tx('Kampung Bermain',570,466,34)
    L=[(b['y'],im('bunga',b['x'],b['y'],58)) for b in J['bunga']]+[(p['y'],im(p['g'],p['x'],p['y'],s=p['s'])) for p in J['pohon']]
    lb=[]
    for r in J['rumah']:
        t=im('rumah-'+r['id'],r['x'],r['y']+26)
        if r['pintu']:t+=im('pintu-'+r['id'],r['x'],r['y']-r['pintuNaik'],r['pintuLebar'])
        if r['id']=='suara':t+=im('segera',r['x'],r['y']-250,200)+tx('Segera',r['x'],r['y']-292,36)
        w=len(r['nama'])*22+80;lb.append(im('label',r['x'],r['y']+112,None,.5,1,1,f'scaleX({w/300})')+tx(r['nama'],r['x'],r['y']+68,38))
        L.append((r['y'],t))
    L+=[(1130,im('p-pilot-jalan',490,1160,128)+im('a-pilot-jalan',585,1185,128))]
    return h+''.join(q[1] for q in sorted(L,key=lambda q:q[0]))+''.join(lb)
def atas(jd):return im('bulat',95,170,130,.5,.5)+im('panah',92,164,110,.5,.5)+im('label',540,206,None,.5,1,1.25,f'scaleX({(len(jd)*27+90)/375})')+tx(jd,540,154,48)+im('bulat',985,170,130,.5,.5)+im('ikon-suara',985,164,96,.5,.5)
def main():
    h=f'<img src="{G}latar-main.png" style="left:-660px;top:-100px;width:2400px">'+im('awan',850,420,240)+atas('Dengar dan Tunjuk')+''.join(im('titik-isi' if i<2 else 'titik',400+i*70,290,48,.5,.5) for i in range(5))
    h+=im('gelembung',640,640,760)+tx('Mana sapi?',640,480,76)+im('p-pilot-depan',190,770,300)
    for i,n in enumerate(('h-sapi','h-bebek','h-kucing','k-apel')):
        x=290 if i%2==0 else 790;y=1290+560*(i//2);h+=im('kandang',x,y,470)+im(n,x,y-26,230)+im('pagar',x,y+14,470)
    return h
def dalam():
    h=f'<img src="{G}latar-dalam.png" style="left:-660px;top:-60px;width:2400px">'+atas('Bahasa')
    for i,(n,g) in enumerate((('Dengar dan Tunjuk','h-kucing'),('Lawan Kata','r-buku-terbuka'),('Di Mana Kucing?','kotak-tutup'))):
        x=[290,790,540][i];y=[840,840,1330][i];h+=im('ubin',x,y,460)+im(g,x,y-130,210)+tx(n,x,y-82,44)
    return h+im('p-sekolah-depan',350,2060,330)+im('a-sekolah-depan',730,2060,330)
def bingkai(x,y,w,h,isi,sk,gy=0):return f'<div class=f style="left:{x}px;top:{y}px;width:{w}px;height:{h}px"><div class=w style="transform:scale({sk}) translateY({-gy}px)">{isi}</div></div>'
html=F+bingkai(30,30,486,1010,desa(),.45,330)+bingkai(560,30,486,1010,dalam(),.45)+bingkai(1090,30,486,1010,main(),.45)+bingkai(1620,30,302,1010,desa(),.28,0)
if __name__=='__main__':
    open('/tmp/pr.html','w').write(html)
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--allow-file-access-from-files']);pg=b.new_page(viewport={'width':1960,'height':1080});pg.goto('file:///tmp/pr.html');pg.wait_for_timeout(1500);pg.screenshot(path='/tmp/pr.png');b.close()
