# Menggambar aset kampung (SVG -> PNG) dan tata letaknya. Pakai: python3 alat/gambar.py
import json,re,base64,io,os,math
from playwright.sync_api import sync_playwright
from PIL import Image
A=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));O=A+'/Assets/Resources/Gambar/';S='/home/claude/kerja/www/aset/'
G='#4A3B52'
o=f'stroke="{G}" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"'
def jendela(x,y,w=58,h=58,r=16):return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="#FFE9A8" {o}/><path d="M{x+w/2} {y}V{y+h}M{x} {y+h/2}H{x+w}" {o} stroke-width="4" fill="none"/><path d="M{x+9} {y+20}l11-11" stroke="#fff" stroke-width="6" stroke-linecap="round"/>'
def lubang(x,y,w=84,h=112):return f'<path d="M{x-w/2} {y}V{y-h+w/2}A{w/2} {w/2} 0 0 1 {x+w/2} {y-h+w/2}V{y}Z" fill="#6B4632" {o}/>'
def semak(x,y,s=1,c='#6DBE7B'):return f'<g transform="translate({x} {y}) scale({s})"><path d="M-46 0Q-58-26-32-32Q-24-56 2-46Q26-58 34-32Q58-26 46 0Z" fill="{c}" {o}/><path d="M-26-20q6-8 14-6M8-30q8-4 14 2" stroke="#fff" stroke-width="5" stroke-linecap="round" fill="none" opacity=".45"/></g>'
def tanah():return '<ellipse cx="210" cy="402" rx="196" ry="20" fill="#3F7D52" opacity=".28"/>'
def dinding(c,x=62,y=190,w=296,h=212):return f'<path d="M{x} {y}H{x+w}V{y+h-14}Q{x+w} {y+h} {x+w-14} {y+h}H{x+14}Q{x} {y+h} {x} {y+h-14}Z" fill="{c}" {o}/><path d="M{x+6} {y+8}h{w-12}v18h-{w-12}z" fill="#000" opacity=".08"/>'
def genteng(d,c,garis=''):return f'<path d="{d}" fill="{c}" {o}/>{garis}'
R={}
# Bahasa: atap buku terbuka
R['bahasa']=tanah()+dinding('#FFF3E0')+genteng('M210 78Q120 40 24 84V204Q120 164 210 200Q300 164 396 204V84Q300 40 210 78Z','#F58F7C')+f'<path d="M210 78V200" {o} fill="none"/><path d="M36 92Q124 56 200 88V182Q124 152 36 188ZM384 92Q296 56 220 88V182Q296 152 384 188Z" fill="#FFFDF6"/><g font-family="\'Baloo 2\'" font-weight="800" font-size="66" text-anchor="middle"><text x="118" y="150" fill="#F0806E">A</text><text x="302" y="150" fill="#5FA8E8">b</text></g>'+lubang(210,402)+jendela(88,262)+jendela(274,262)+semak(70,404,.8)+semak(352,404,.7,'#8ACF8A')
# Matematis: toko berhitung, atap bergaris dan sempoa
R['matematis']=tanah()+dinding('#FFF6DC')+genteng('M40 196L84 92H336L380 196Z','#F7BE4F')+''.join(f'<path d="M{84+i*42} 92H{84+(i+1)*42}L{40+(i+1)*56.7:.0f} 196V210a28 22 0 0 1-56.700 0V196Z" fill="{"#fff" if i%2 else "#F7BE4F"}" {o}/>'.replace('M','M',1) for i in range(6))+f'<rect x="124" y="28" width="172" height="78" rx="14" fill="#C98A4B" {o}/><rect x="138" y="40" width="144" height="54" rx="6" fill="#FFF8E8"/><path d="M138 54H282M138 78H282" stroke="{G}" stroke-width="4"/>'+''.join(f'<circle cx="{x}" cy="{y}" r="10" fill="{c}" stroke="{G}" stroke-width="3.500"/>' for x,y,c in((156,54,'#F0806E'),(178,54,'#F0806E'),(200,54,'#F0806E'),(262,54,'#F0806E'),(156,78,'#5FA8E8'),(240,78,'#5FA8E8'),(262,78,'#5FA8E8')))+lubang(210,402)+jendela(84,268)+jendela(278,268)
# Spasial: rumah balok
R['spasial']=tanah()+f'<rect x="58" y="232" width="150" height="170" rx="12" fill="#7CC0F0" {o}/><rect x="212" y="232" width="150" height="170" rx="12" fill="#A9D8F7" {o}/><path d="M50 232L133 140L216 232Z" fill="#F7A65C" {o}/><path d="M212 228V206A75 75 0 0 1 362 206V228Z" fill="#F59AC0" {o}/><rect x="112" y="58" width="78" height="78" rx="10" fill="#79CB8D" transform="rotate(-8 151 97)" {o}/><circle cx="287" cy="88" r="40" fill="#F7BE4F" {o}/><path d="M270 82q17-16 34 0" stroke="#fff" stroke-width="6" fill="none" stroke-linecap="round"/>'+lubang(210,402)+f'<circle cx="112" cy="296" r="27" fill="#FFE9A8" {o}/><path d="M308 268l30 52h-60z" fill="#FFE9A8" {o}/>'
# Memori: rumah kartu
kartu=lambda x,y,a,c,t:f'<g transform="translate({x} {y}) rotate({a})"><rect x="-44" y="-58" width="88" height="116" rx="13" fill="#FFFDF6" {o}/><rect x="-33" y="-47" width="66" height="94" rx="8" fill="{c}"/>{t}</g>'
bt=lambda s:f'<path transform="scale({s})" d="M0-26L7-8L26-8L11 4L17 23L0 11L-17 23L-11 4L-26-8L-7-8Z" fill="#FFE9A8" stroke="{G}" stroke-width="4" stroke-linejoin="round"/>'
R['memori']=tanah()+dinding('#EFEAFB')+genteng('M34 204L120 108H300L386 204Z','#A998EE')+kartu(140,102,-16,'#CFC4F7',bt(1))+kartu(280,102,16,'#CFC4F7',bt(1))+kartu(210,84,0,'#F59AC0','<text y="22" font-family="\'Baloo 2\'" font-weight="800" font-size="62" text-anchor="middle" fill="#fff">?</text>')+lubang(210,402)+jendela(86,266)+jendela(276,266)+semak(354,404,.75)
# Alam: rumah pohon
R['alam']=tanah()+f'<path d="M150 402Q176 330 160 236H262Q244 330 272 402Q248 392 238 404Q210 390 186 404Q172 392 150 402Z" fill="#A9713F" {o}/><path d="M60 214Q14 196 34 146Q26 92 86 88Q110 26 178 44Q232 10 278 50Q348 46 354 104Q408 128 382 180Q376 226 318 222Q268 246 210 230Q150 248 60 214Z" fill="#79CB8D" {o}/><path d="M88 128q20-26 50-18M200 78q26-18 52 2M286 132q24-10 42 8" stroke="#fff" stroke-width="8" stroke-linecap="round" fill="none" opacity=".4"/>'+''.join(f'<circle cx="{x}" cy="{y}" r="13" fill="#F0806E" stroke="{G}" stroke-width="4"/>' for x,y in((104,172),(318,96),(338,176),(168,92)))+f'<rect x="146" y="124" width="128" height="92" rx="12" fill="#F2C78B" {o}/><path d="M132 130L210 76L288 130Z" fill="#F7A65C" {o}/>'+jendela(184,146,52,52,26)+lubang(210,402,76,104)+semak(94,406,.9)+semak(330,406,.85,'#8ACF8A')
# Sosial: joglo
R['sosial']=tanah()+f'<rect x="36" y="378" width="348" height="26" rx="8" fill="#D9B48A" {o}/><path d="M80 232H340V380H80Z" fill="#FFF1DC" {o}/>'+genteng('M14 238Q92 204 132 152H288Q328 204 406 238Z','#F7A65C')+genteng('M126 156Q150 96 170 64H250Q270 96 294 156Z','#EE8F45')+f'<path d="M170 64Q210 48 250 64" {o} fill="none"/><path d="M60 218Q180 200 360 218M150 126H270" stroke="#fff" stroke-width="5" opacity=".4" fill="none"/>'+''.join(f'<rect x="{x}" y="238" width="18" height="142" rx="6" fill="#B9743E" {o}/>' for x in(56,346))+lubang(210,380,84,106)+jendela(100,270,56,52,10)+jendela(264,270,56,52,10)
# Main Bersama: tenda
pita=['#F59AC0','#FFFDF6'];xs=[40,97,154,210,266,323,380]
R['m']=tanah()+''.join(f'<path d="M{xs[i]} 214L{xs[i+1]} 214L{70+(xs[i+1]-40)*.824:.0f} 402L{70+(xs[i]-40)*.824:.0f} 402Z" fill="{pita[i%2]}"/>' for i in range(6))+f'<path d="M40 214H380L350 402H70Z" fill="none" {o}/>'+''.join(f'<path d="M210 62L{xs[i]} 206a28 20 0 0 0 57 0Z" fill="{pita[(i+1)%2]}" {o}/>' for i in range(6))+f'<path d="M210 62V14" {o}/><path d="M210 14L262 30L210 46Z" fill="#F7BE4F" {o}/>'+f'<path d="M168 402V310Q210 262 252 310V402Z" fill="#6B4632" {o}/><path d="M168 402Q192 356 172 306Q210 262 210 262Q166 280 150 402Z" fill="#F7BE4F" {o}/><path d="M252 402Q228 356 248 306Q210 262 210 262Q254 280 270 402Z" fill="#F7BE4F" {o}/>'+f'<g transform="translate(330 372) rotate(12)"><rect x="-26" y="-26" width="52" height="52" rx="11" fill="#fff" {o}/><circle cx="-10" cy="-10" r="5" fill="{G}"/><circle cx="10" cy="10" r="5" fill="{G}"/><circle r="5" fill="{G}"/></g>'
# Lawas: rumah panggung dengan layangan
R['l']=tanah()+''.join(f'<rect x="{x}" y="340" width="18" height="64" rx="5" fill="#A9713F" {o}/>' for x in(78,142,260,324))+f'<rect x="56" y="222" width="308" height="122" rx="10" fill="#E8C08A" {o}/><path d="M62 252H358M62 284H358M62 316H358" stroke="#C99A60" stroke-width="4"/>'+genteng('M22 226Q74 176 72 92Q210 142 348 92Q346 176 398 226Z','#62C6B8')+f'<path d="M84 122Q210 166 336 122M64 180Q210 214 356 180" stroke="#fff" stroke-width="5" opacity=".45" fill="none"/>'+lubang(210,344,76,100)+jendela(92,252,54,50,10)+jendela(274,252,54,50,10)+f'<path d="M176 402L186 344H234L244 402Z" fill="#C98A4B" {o}/><path d="M182 364H238M179 383H241" {o}/>'+f'<path d="M330 92Q352 60 340 30" stroke="{G}" stroke-width="3.500" fill="none"/><g transform="translate(330 22) rotate(18) scale(.8)"><path d="M0-46L34 0L0 50L-34 0Z" fill="#F0806E" {o}/><path d="M0-46V50M-34 0H34" stroke="{G}" stroke-width="4"/></g>'
# Gimbot: rumah berbentuk gimbot
R['g']=tanah()+f'<rect x="76" y="44" width="268" height="360" rx="34" fill="#C3DE6E" {o}/><rect x="104" y="72" width="212" height="142" rx="18" fill="#6C7A4A" {o}/><rect x="118" y="86" width="184" height="114" rx="8" fill="#DCEBB0"/>'+''.join(f'<rect x="{x}" y="{y}" width="18" height="18" rx="3" fill="#6C7A4A"/>' for x,y in((136,176),(156,176),(176,176),(156,156),(216,176),(236,176),(256,176),(276,176),(256,156),(200,104),(200,124),(220,124)))+f'<path d="M104 268h22v-22h26v22h22v26h-22v22h-26v-22h-22z" fill="{G}"/><circle cx="286" cy="262" r="19" fill="#F0806E" {o}/><circle cx="262" cy="304" r="19" fill="#F7BE4F" {o}/>'+lubang(210,404,78,92)
# Berkreasi: studio lukis
R['k']=tanah()+dinding('#FFF6E4')+genteng('M40 200L210 74L380 200Z','#F4D58A')+f'<g transform="translate(210 112) rotate(-10)"><path d="M0-62C48-62 82-34 82 0C82 30 54 26 42 32S40 58 8 60C-44 62-82 34-82 0S-48-62 0-62Z" fill="#C98A4B" {o}/>'+''.join(f'<circle cx="{x}" cy="{y}" r="13" fill="{c}" stroke="{G}" stroke-width="3.500"/>' for x,y,c in((-46,-14,'#F0806E'),(-14,-36,'#F7BE4F'),(26,-34,'#79CB8D'),(54,-8,'#5FA8E8'),(-42,22,'#A998EE')))+'</g>'+lubang(210,402)+jendela(84,268)+jendela(278,268)+f'<path d="M356 402L372 296M396 402L380 296M376 402V330" {o}/><rect x="336" y="296" width="76" height="58" rx="6" fill="#fff" {o}/><path d="M346 344q14-26 26-10t28-14" stroke="#5FA8E8" stroke-width="6" fill="none" stroke-linecap="round"/>'
# Suara: panggung angklung (segera)
R['suara']=tanah()+f'<path d="M50 402V170Q210 20 370 170V402Z" fill="#8C7BD8" {o}/><path d="M82 366V188Q210 70 338 188V366Z" fill="#3E3763" {o}/><path d="M82 188Q210 70 338 188Q300 232 262 190Q210 236 158 190Q120 232 82 188Z" fill="#F0806E" {o}/><rect x="30" y="362" width="360" height="42" rx="10" fill="#C98A4B" {o}/>'+f'<path d="M132 226H288M132 344H288" stroke="#F2C78B" stroke-width="10" stroke-linecap="round"/>'+''.join(f'<rect x="{148+i*40}" y="{214+i*6}" width="17" height="{128-i*14}" rx="8" fill="#F7D79A" {o} stroke-width="4"/>' for i in range(4))+f'<g fill="#FFE9A8" stroke="{G}" stroke-width="4"><path d="M66 118q0-14 14-14t12 12-13 12-13-10ZM90 114V64l34-8v18l-28 7"/><path d="M322 74q0-14 14-14t12 12-13 12-13-10ZM346 70V24"/></g>'
R={k:re.sub(r'(\d\.\d)00\b',r'\1',v) for k,v in R.items()}
pintu=lambda c:f'<path d="M3 112V42A39 39 0 0 1 81 42V112Z" fill="{c}" {o}/><path d="M18 100V44A24 24 0 0 1 66 44V100Z" fill="#fff" opacity=".22"/><circle cx="66" cy="70" r="5.500" fill="#FFE08A" stroke="{G}" stroke-width="3"/>'
pohon=lambda c,d:f'<ellipse cx="100" cy="246" rx="62" ry="10" fill="#3F7D52" opacity=".28"/><path d="M84 246Q94 200 88 150H112Q106 200 118 246Z" fill="#A9713F" {o}/><path d="M34 168Q2 148 22 112Q10 66 58 60Q74 14 116 26Q168 22 170 72Q206 98 182 140Q172 180 128 172Q80 192 34 168Z" fill="{c}" {o}/><path d="M50 96q10-20 34-18M112 56q18-6 28 8M126 122q16-2 24 10" stroke="#fff" stroke-width="8" stroke-linecap="round" fill="none" opacity=".4"/>{d}'
buah=''.join(f'<circle cx="{x}" cy="{y}" r="9" fill="#F0806E" stroke="{G}" stroke-width="3.500"/>' for x,y in((62,130),(104,96),(150,104),(112,146)))
kelapa=f'<ellipse cx="100" cy="286" rx="52" ry="9" fill="#3F7D52" opacity=".28"/><path d="M92 286Q82 200 112 104L128 108Q106 200 116 286Z" fill="#C08A55" {o}/><g fill="#6DBE7B" {o}><path d="M118 104Q70 58 14 92Q58 86 118 112Z"/><path d="M118 104Q176 52 200 104Q160 88 118 112Z"/><path d="M118 104Q82 26 36 34Q84 56 114 112Z"/><path d="M118 104Q142 22 186 32Q146 56 124 112Z"/></g><circle cx="106" cy="116" r="12" fill="#A9713F" {o}/><circle cx="130" cy="118" r="12" fill="#A9713F" {o}/>'
awan=f'<path d="M30 92Q2 90 8 64Q12 42 38 46Q46 10 88 16Q118-2 146 24Q190 14 196 50Q230 52 226 76Q222 94 196 92Z" fill="#fff"/><path d="M30 92Q2 90 8 64Q14 82 46 82H200Q222 82 226 70Q224 94 196 92Z" fill="#BFDDF0" opacity=".7"/>'
sapu_kabut='';N={}
for k,v in R.items():N['rumah-'+k]=(420,430,v)
WP={'bahasa':'#F58F7C','matematis':'#F7BE4F','spasial':'#F7A65C','memori':'#A998EE','alam':'#8C5A36','sosial':'#B9743E','l':'#8C5A36','g':'#6C7A4A','k':'#79CB8D'}
for k,c in WP.items():N['pintu-'+k]=(84,115,pintu(c))
N.update({'pohon-1':(200,262,pohon('#79CB8D','')),'pohon-2':(200,262,pohon('#5DB585',buah)),'kelapa':(210,300,kelapa),'awan':(236,100,awan),
 'semak':(120,70,semak(60,64,1.05)),'bunga':(70,70,''.join(f'<circle cx="{35+16*math.cos(a/57.3):.1f}" cy="{30+16*math.sin(a/57.3):.1f}" r="11" fill="#fff" stroke="{G}" stroke-width="3"/>' for a in range(0,360,72))+f'<circle cx="35" cy="30" r="9" fill="#F7BE4F" stroke="{G}" stroke-width="3"/>'),
 'papan':(300,150,f'<path d="M70 146V80M230 146V80" stroke="#A9713F" stroke-width="16" stroke-linecap="round"/><rect x="8" y="10" width="284" height="92" rx="20" fill="#F2C78B" {o}/><rect x="22" y="23" width="256" height="66" rx="12" fill="#FFF6E4"/>'),
 'label':(300,74,'<rect x="4" y="4" width="292" height="60" rx="30" fill="#4A3B52" opacity=".22"/><rect x="4" y="0" width="292" height="60" rx="30" fill="#fff"/>'),
 'gelembung':(640,230,f'<path d="M36 6H604Q634 6 634 36V148Q634 178 604 178H190L138 222L146 178H36Q6 178 6 148V36Q6 6 36 6Z" fill="#fff" {o}/>'),
 'bulat':(110,116,f'<circle cx="55" cy="60" r="48" fill="#8F8AB3"/><circle cx="55" cy="53" r="48" fill="#fff" {o}/>'),
 'panah':(110,110,f'<path d="M64 32L40 55L64 78" fill="none" stroke="{G}" stroke-width="12" stroke-linecap="round" stroke-linejoin="round"/>'),
 'ikon-suara':(110,110,f'<path d="M28 46H42L60 30V80L42 64H28Z" fill="{G}" stroke="{G}" stroke-width="5" stroke-linejoin="round"/><path d="M72 42Q82 55 72 68M82 32Q98 55 82 78" fill="none" stroke="{G}" stroke-width="7" stroke-linecap="round"/>'),
 'ubin':(420,360,f'<rect x="8" y="16" width="404" height="338" rx="44" fill="#8F8AB3"/><rect x="8" y="6" width="404" height="332" rx="44" fill="#fff" stroke="#8F8AB3" stroke-width="6"/>'),
 'kandang':(420,400,f'<ellipse cx="210" cy="384" rx="186" ry="14" fill="#3F7D52" opacity=".28"/><path d="M34 382V176L210 40L386 176V382Z" fill="#E3895A" {o}/><path d="M66 382V196L210 88L354 196V382Z" fill="#6B4632"/><path d="M14 186L210 30L406 186" fill="none" stroke="{G}" stroke-width="34" stroke-linecap="round" stroke-linejoin="round"/><path d="M14 186L210 30L406 186" fill="none" stroke="#FFF1DC" stroke-width="22" stroke-linecap="round" stroke-linejoin="round"/>'),
 'pagar':(420,130,f'<rect x="20" y="44" width="380" height="22" rx="8" fill="#F2D9AE" {o}/><rect x="20" y="88" width="380" height="22" rx="8" fill="#F2D9AE" {o}/>'+''.join(f'<path d="M{x} 124V30L{x+22} 8L{x+44} 30V124Z" fill="#FFF1DC" {o}/>' for x in range(26,370,64))),
 'meja':(420,250,f'<path d="M70 70V240M350 70V240" stroke="{G}" stroke-width="32" stroke-linecap="round"/><path d="M70 70V240M350 70V240" stroke="#B9743E" stroke-width="22" stroke-linecap="round"/><rect x="12" y="24" width="396" height="48" rx="18" fill="#E3A567" {o}/><path d="M34 42H250" stroke="#fff" stroke-width="7" stroke-linecap="round" opacity=".45"/>'),
 'kotak-belakang':(330,130,f'<path d="M20 120L62 40H268L310 120Z" fill="#B9803F" {o}/>'),
 'kotak-depan':(330,230,f'<path d="M20 20H310V206Q310 222 294 222H36Q20 222 20 206Z" fill="#F2C27B" {o}/><path d="M20 20L2 60M310 20L328 60" {o}/><path d="M165 130l15 30 33 5-24 23 6 33-30-15" fill="#F0806E" opacity="0"/><rect x="118" y="92" width="94" height="58" rx="12" fill="#FFF1DC" {o}/>'),
 'kotak-tutup':(330,270,f'<rect x="20" y="40" width="290" height="222" rx="16" fill="#F2C27B" {o}/><rect x="6" y="16" width="318" height="56" rx="14" fill="#E3A567" {o}/><path d="M165 16V262" stroke="{G}" stroke-width="44"/><path d="M165 18V260" stroke="#F0806E" stroke-width="34"/>'),
 'bintang':(120,120,f'<path d="M60 8L76 42L113 46L86 72L93 109L60 91L27 109L34 72L7 46L44 42Z" fill="#FFD35C" stroke="{G}" stroke-width="6" stroke-linejoin="round"/>'),
 'bintang-kosong':(120,120,f'<path d="M60 8L76 42L113 46L86 72L93 109L60 91L27 109L34 72L7 46L44 42Z" fill="#fff" opacity=".85" stroke="#B9B3CC" stroke-width="6" stroke-linejoin="round"/>'),
 'titik':(48,48,f'<circle cx="24" cy="24" r="18" fill="#fff" stroke="{G}" stroke-width="5"/>'),'titik-isi':(48,48,f'<circle cx="24" cy="24" r="18" fill="#79CB8D" stroke="{G}" stroke-width="5"/>'),
 'potong':(26,26,'<rect x="3" y="3" width="20" height="20" rx="6" fill="#fff"/>'),'putih':(8,8,'<rect width="8" height="8" fill="#fff"/>'),
 'segera':(230,80,f'<rect x="4" y="4" width="222" height="68" rx="16" fill="#FFE08A" {o}/>')})
# ---- tata letak: satuan piksel, 1080 lebar, y ke bawah ----
urut=[('bahasa','Bahasa'),('matematis','Matematis'),('spasial','Spasial'),('memori','Memori'),('alam','Alam'),('sosial','Sosial'),('m','Main Bersama'),('l','Permainan Lawas'),('g','Gimbot'),('k','Berkreasi'),('suara','Suara')]
H=3560;rum=[]
for i,(k,n) in enumerate(urut):
    b,s=divmod(i,2);x=236 if s==0 else 846;y=900+b*500+(150 if s else 0)
    if k=='suara':x=236;y=900+5*500+20
    rum.append(dict(id=k,nama=n,x=x,y=y,pintuNaik=dict(l=60,sosial=24).get(k,0),pintuLebar=dict(l=72,sosial=80,g=74,alam=72).get(k,80),pintu=k not in('m','suara'),buka=k=='bahasa'))
jl=[[540+70*math.sin((t-700)/330),t] for t in range(700,H+61,20)]
poh=[['pohon-1',560,790,.8],['kelapa',70,1010,.95],['pohon-2',1010,820,.9],['pohon-1',1030,1210,.8],['kelapa',1040,1720,.95],['pohon-2',60,1510,.8],['pohon-1',50,2030,.85],['kelapa',60,2530,.95],['pohon-2',1030,2220,.85],['pohon-1',1036,2720,.85],['kelapa',1010,3330,1],['pohon-2',860,3400,1],['pohon-1',50,3040,.8],['semak',420,1190,.9],['semak',690,1500,.9],['semak',400,1860,.8],['semak',690,2360,.9],['semak',400,2660,.9],['semak',700,3300,1]]
bun=[[430,960,0],[660,960,1],[380,1330,2],[700,1720,3],[430,2170,4],[720,1980,0],[380,2480,1],[680,2700,2],[420,2960,3],[700,3140,4],[640,3440,0],[450,3420,2]]
json.dump(dict(lebar=1080,tinggi=H,rumah=rum,jalan=[dict(x=round(a),y=b) for a,b in jl],pohon=[dict(g=a,x=b,y=c,s=d) for a,b,c,d in poh],bunga=[dict(x=a,y=b,w=c) for a,b,c in bun]),open(A+'/Assets/Resources/Data/kampung.json','w'),indent=0)
# ---- latar: lebar 2400 (melebar untuk tab dan posisi mendatar) ----
L=2400;dx=(L-1080)/2;pj='M'+'L'.join(f'{a+dx:.0f} {b}' for a,b in jl)
cab=''.join(f'<path d="M{r["x"]+dx} {r["y"]-6}Q{r["x"]+dx} {r["y"]+78} {(r["x"]+540)/2+dx} {r["y"]+84}T{540+70*math.sin((r["y"]+96-700)/330)+dx:.0f} {r["y"]+96}" />' for r in rum)
latar=f'''<defs><linearGradient id="l" x2="0" y2="1"><stop offset="0" stop-color="#8FD3F5"/><stop offset="1" stop-color="#DDF3FC"/></linearGradient></defs><rect width="{L}" height="{H}" fill="url(#l)" style="height:760px"/>
<circle cx="{dx+850}" cy="190" r="120" fill="#FFF3C4" opacity=".6"/><circle cx="{dx+850}" cy="190" r="78" fill="#FFE08A"/>
<path d="M0 520Q260 330 560 470T1100 420T1700 460T{L} 400V{H}H0Z" fill="#BFE6CF"/><path d="M0 610Q380 450 760 590T1500 560T{L} 580V{H}H0Z" fill="#A8DDB0"/>
<path d="M0 700Q500 610 1200 690T{L} 670V{H}H0Z" fill="#93D39A"/>'''+''.join(f'<path d="M0 {y}Q600 {y-70} 1200 {y}T{L} {y-20}V{y+260}Q1800 {y+330} 1200 {y+260}T0 {y+270}Z" fill="{c}"/>' for y,c in((960,'#9CD8A0'),(1480,'#8ACD93'),(1990,'#9CD8A0'),(2500,'#8ACD93'),(3010,'#9CD8A0')))+f'''
<g fill="none" stroke-linecap="round" stroke-linejoin="round"><g stroke="#D9B983" stroke-width="86">{cab}</g><path d="{pj}" stroke="#D9B983" stroke-width="158"/><g stroke="#F6E2B8" stroke-width="70">{cab}</g><path d="{pj}" stroke="#F6E2B8" stroke-width="140"/><path d="{pj}" stroke="#FFF6E0" stroke-width="7" stroke-dasharray="30 40"/></g>'''+''.join(f'<path d="M{(i*397)%L} {760+(i*173)%2760}q6-16 12 0M{(i*397)%L+10} {760+(i*173)%2760}q6-20 12 0" stroke="#6DB97C" stroke-width="5" fill="none" stroke-linecap="round"/>' for i in range(90) if not dx+380<(i*397)%L<dx+700)
N['latar']=(L,H,latar)
kelas=f'<rect width="2400" height="2400" fill="#CDEBFA"/><path d="M0 760Q500 620 1200 740T2400 700V2400H0Z" fill="#BFE6CF"/><path d="M0 900Q600 790 1200 890T2400 860V2400H0Z" fill="#A8DDB0"/><path d="M0 1500Q700 1430 1200 1490T2400 1470V2400H0Z" fill="#93D39A"/><path d="M0 2050Q700 1990 1300 2050T2400 2030V2400H0Z" fill="#7FC58A"/>'
N['latar-main']=(2400,2400,kelas)
dalam=f'<rect width="2400" height="2400" fill="#FFE9D2"/>'+''.join(f'<path d="M{x} 0V1720" stroke="#FFDCBD" stroke-width="60"/>' for x in range(60,2400,200))+f'<rect y="1700" width="2400" height="700" fill="#E0AE78"/><rect y="1690" width="2400" height="36" fill="#FFF6E4"/>'+''.join(f'<path d="M0 {y}H2400" stroke="#CF9A63" stroke-width="6"/>' for y in range(1830,2400,130))+f'<ellipse cx="1200" cy="2010" rx="560" ry="130" fill="#F7A9A0"/><ellipse cx="1200" cy="2010" rx="470" ry="100" fill="#FFD0C4"/>'
N['latar-dalam']=(2400,2400,dalam)
SK={'latar':.62,'latar-main':.5,'latar-dalam':.5}
def simpan(im,n):im.save(O+n+'.png')
def ambil(f,k):
    s=open(S+f+'.js').read();m=re.search(r'"%s": ?"data:image/[a-z]+;base64,([^"]+)"'%re.escape(k),s);return Image.open(io.BytesIO(base64.b64decode(m.group(1)))).convert('RGBA')
nm=lambda k:k.lower().replace(' ','-')
if __name__=='__main__':
    for f in os.listdir(O):os.remove(O+f)
    huruf=open('/home/claude/kerja/src/template.html').read();ff='@font-face{font-family:"Baloo 2";font-weight:100 900;src:url(file:///home/claude/kerja/www/fonts/baloo-2-latin-800-normal.woff2)}'
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--allow-file-access-from-files']);pg=b.new_page(viewport={'width':2400,'height':3600})
        for n,(w,h,s) in N.items():
            k=SK.get(n,1);W,Hh=round(w*k),round(h*k);open('/tmp/g.html','w').write(f'<style>{ff}body{{margin:0;background:transparent}}</style><svg width="{W}" height="{Hh}" viewBox="0 0 {w} {h}">{s}</svg>')
            pg.goto('file:///tmp/g.html');pg.evaluate('document.fonts.load("800 20px \\"Baloo 2\\"").then(()=>1)');pg.screenshot(path=O+n+'.png',clip=dict(x=0,y=0,width=W,height=Hh),omit_background=True)
        # emotikon
        em=open('/home/claude/kerja/src/g24.js').read()
        b.close()
    for c in 'pa':
        for k in('pilot-depan','pilot-jalan','sekolah-depan'):simpan(ambil('badan',f'{c}-{k}'),f'{c}-{k}')
        for e in('senang','sorak','wah','bingung'):simpan(ambil('maskot',f'{c}-{e}'),f'{c}-{e}')
    for k in('Kucing','Anjing','Ayam','Bebek','Sapi','Gajah','Kelinci','Kuda','Monyet','Panda','Katak'):simpan(ambil('hewan-1' if '"%s"'%k in open(S+'hewan-1.js').read() else 'hewan-2',k),'h-'+nm(k))
    for k in('Apel','Pisang','Jeruk','Semangka','Mobil','Bus','Sepeda','Perahu'):simpan(ambil('kenal-1',k),'k-'+nm(k))
    for k in('Buku','Bantal','Gelas','Bola pantai'):simpan(ambil('benda',k),'b-'+nm(k))
    for k in('buku_terbuka','buku_tertutup','selimut_berantakan','selimut_terlipat','boneka_beruang'):simpan(ambil('rumah',k),'r-'+k.replace('_','-'))
    print(len(os.listdir(O)),sum(os.path.getsize(O+f) for f in os.listdir(O))//1024,'KB')
