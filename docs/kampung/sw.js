/* Menyimpan seluruh kampung di perangkat supaya bisa dimainkan tanpa internet. */
const V='kampung-0.1.1-6d3a2551',B=["./", "index.js", "index.pck", "index.wasm", "index.icon.png", "index.png", "index.apple-touch-icon.png", "index.audio.worklet.js", "index.audio.position.worklet.js", "kampung.webmanifest"];
/* Diunduh bertahap (3 sekaligus) dan dicoba ulang, supaya satu berkas yang gagal tidak membatalkan semuanya. */
const ambil=async(c,u)=>{for(let i=0;;i++){try{const r=await fetch(new Request(u,{cache:i?'reload':'no-cache'}));if(!r.ok)throw r.status;await c.put(u,r);return}catch(e){if(i>=5)throw e;await new Promise(z=>setTimeout(z,700*Math.pow(2,i)))}}};
self.addEventListener('install',e=>{e.waitUntil((async()=>{const c=await caches.open(V),q=B.slice();await Promise.all([1,2,3].map(async()=>{while(q.length)await ambil(c,q.shift())}));await self.skipWaiting()})())});
self.addEventListener('activate',e=>{e.waitUntil(caches.keys().then(k=>Promise.all(k.filter(x=>x.startsWith('kampung-')&&x!==V).map(x=>caches.delete(x)))).then(()=>self.clients.claim()))});
self.addEventListener('fetch',e=>{const r=e.request,u=new URL(r.url);if(r.method!=='GET'||u.origin!==location.origin)return;
  e.respondWith((async()=>{const c=await caches.open(V),h=await c.match(r.mode==='navigate'?'./':u.pathname,{ignoreSearch:true});if(!h)return fetch(r);
    const g=/^bytes=(\d+)-(\d*)$/.exec(r.headers.get('range')||'');if(!g)return h;
    const b=await h.arrayBuffer(),s=+g[1],t=g[2]?Math.min(+g[2],b.byteLength-1):b.byteLength-1;return new Response(b.slice(s,t+1),{status:206,headers:{'Content-Type':h.headers.get('Content-Type')||'audio/mpeg','Content-Range':'bytes '+s+'-'+t+'/'+b.byteLength,'Content-Length':String(t-s+1),'Accept-Ranges':'bytes'}})})())});
