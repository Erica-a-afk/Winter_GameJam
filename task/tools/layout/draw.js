// 섬 하나의 층과 비탈과 판을 위에서 본 그림(ppm)과 길 점검: node draw.js Plain
const fs=require('fs');const M=require('./shape.js');const L=require('./lay.js');const raw=M.raw;
for(const n in L){const d=L[n];let v=raw[n].map(p=>({o:p.o,v:p.v.map(q=>[...q])}));for(const i in d.sock)for(const k in d.sock[i]){const[a,b]=k.split(',').map(Number),t=d.sock[i][k].split(',').map(Number);let best=v[i].v.reduce((m,q)=>Math.hypot(q[0]-a,q[1]-b)<Math.hypot(m[0]-a,m[1]-b)?q:m);[best[0],best[1]]=t}
 for(const i in d.reshape||{})v[i].v=d.reshape[i].split(' ').map(q=>q.split(',').map(Number));
 v=v.filter((_,i)=>!(d.drop||[]).includes(i));d.pieces=v;d.S=v.map(p=>({o:p.o,L:M.smooth(p.v)}));d.P={};for(const k in d.lv)d.P[k]={h:d.lv[k][0],v:d.lv[k][1].split(' ').map(q=>q.split(',').map(Number)),};for(const k in d.P)d.P[k].L=M.smooth(d.P[k].v);if(d.land)M.S[n].land.push(...d.land)}
const box=l=>{let a=1e9,b=1e9,c=-1e9,e=-1e9;for(const[x,y]of l){a=Math.min(a,x);b=Math.min(b,y);c=Math.max(c,x);e=Math.max(e,y)}return[a,b,c,e]};
for(const n in L){for(const s of L[n].S)s.b=box(s.L);for(const k in L[n].P)L[n].P[k].b=box(L[n].P[k].L)}
const si=(n,x,y)=>{let k=-50;for(const p of L[n].S){const b=p.b,a=Math.hypot(Math.max(0,b[0]-x,x-b[2]),Math.max(0,b[1]-y,y-b[3]));if(-a<=k)continue;k=Math.max(k,a>10?-a:M.ins(p.L,x,y))}return k};
const inl=(n,x,y)=>Math.max(M.inl(n,x,y),...L[n].S.filter(s=>s.o).map(s=>{const b=s.b,a=Math.hypot(Math.max(0,b[0]-x,x-b[2]),Math.max(0,b[1]-y,y-b[3]));return a>4?-9:M.ins(s.L,x,y)}));
const reg=(n,x,y)=>{let r='F';for(const k in L[n].P){const p=L[n].P[k],b=p.b;if(x<b[0]||y<b[1]||x>b[2]||y>b[3])continue;if(M.ins(p.L,x,y)>0)r=k}return r};
// 해협: 던지는 곶은 층 C/R, 받는 곶은 F
const st=(n)=>M.X.flatMap(([a,p,b,q])=>[[a,p,b,q,1],[b,q,a,p,-1]]).filter(t=>t[0]==n).map(([a,p,b,q,s])=>{const A=[M.P[a][0]+p[0],M.P[a][1]+p[1]],B=[M.P[b][0]+q[0],M.P[b][1]+q[1]],m=[(A[0]+B[0])/2-M.P[n][0],(A[1]+B[1])/2-M.P[n][1]],l=Math.hypot(B[0]-A[0],B[1]-A[1]),w=[(B[0]-A[0])/l,(B[1]-A[1])/l];return{up:s>0,root:p,to:b,stand:[m[0]-w[0]*6.3,m[1]-w[1]*6.3],tip:[m[0]-w[0]*8.3,m[1]-w[1]*8.3]}});
module.exports={L,M,si,inl,reg,st};
if(require.main===module){const which=process.argv.slice(2);for(const n of which){const s=5,x0=-98,y1=80,W=196*s,H=146*s,buf=Buffer.alloc(W*H*3),d=L[n],G=1,NX=196*2,NZ=146*2;
 // 걷기: 반칸 0.5m. 층 경계는 막히고 비탈만 잇는다
 const X=i=>x0+i/2,Y=j=>y1-j/2,id=(i,j)=>j*NX+i;const R=new Array(NX*NZ),S=new Float32Array(NX*NZ),I=new Float32Array(NX*NZ);const cape=st(n);
 const ramps=Object.entries(d.ramp).map(([k,r])=>({k,a:r[0],b:r[1],p:[r[2],r[3]],q:[r[4],r[5]]}));
 const on=(r,x,y,w)=>{const e=[r.q[0]-r.p[0],r.q[1]-r.p[1]],l=Math.hypot(...e),t=((x-r.p[0])*e[0]+(y-r.p[1])*e[1])/l,c=Math.abs((x-r.p[0])*e[1]-(y-r.p[1])*e[0])/l;return t>-.4&&t<l+.4&&c<w?t/l:-1};
 for(let j=0;j<NZ;j++)for(let i=0;i<NX;i++){const x=X(i),y=Y(j),k=id(i,j);R[k]=reg(n,x,y);S[k]=si(n,x,y);I[k]=inl(n,x,y);for(const c of cape){const dd=M.line2([c.root,c.tip],x,y);if(dd<(c.up?7:6)&&!(c.up&&0))R[k]=c.up?(d.capeOf?.[c.to]||(n=='Plain'&&c.to=='Desert'?'R':'C')):'F'}}
 const edge=(k)=>{for(const o of[-2,2,-2*NX,2*NX])if(R[k+o]!==undefined&&R[k+o]!=R[k])return true;return false};
 const walk=(cut,open)=>{const seen=new Uint8Array(NX*NZ);const ok=k=>{const i=k%NX,j=(k/NX)|0;if(I[k]<1)return false;if(cut&&S[k]>-.9)return false;const x=X(i),y=Y(j);for(const r of ramps){const t=on(r,x,y,2);if(t>=0){if(!open.includes(r.k)&&t>.35&&t<.65)return false;return true}}for(const r of ramps){const t=on(r,x,y,3.1);if(t>.1&&t<.9)return false}return!edge(k)};
  const q=[id(Math.round((d.seat[0]+2.5-x0)*2),Math.round((y1-d.seat[1]+2)*2))];seen[q[0]]=1;while(q.length){const k=q.pop();for(const o of[-1,1,-NX,NX]){const m=k+o;if(m<0||m>=NX*NZ||seen[m]||!ok(m))continue;seen[m]=1;q.push(m)}}return seen};
 const near=(sn,[x,y],r=2.5)=>{for(let a=-r;a<=r;a+=.5)for(let b=-r;b<=r;b+=.5){const k=id(Math.round((x+a-x0)*2),Math.round((y1-y-b)*2));if(sn[k])return true}return false};
 const all=Object.keys(d.ramp),msg=[];const pts={...(d.treasure?{보물:d.treasure}:{}),심장:d.heart,해변:M.S[n].b[0]};for(const c of cape)pts[(c.up?'던짐':'받음')+c.to]=c.stand;for(const r of ramps){pts[r.k+'아래']=r.p;pts[r.k+'위']=r.q}
 const w0=walk(true,[]),w1=walk(true,all),w2=walk(false,all);msg.push('문 닫음/줄기 닿음: '+Object.keys(pts).filter(p=>near(w0,pts[p])).join(' '));msg.push('문 다 열어도 줄기에서 못 감: '+Object.keys(pts).filter(p=>!near(w1,pts[p])).join(' '));
 for(const r of ramps){const w=walk(false,all.filter(k=>k!=r.k)),z=Object.keys(pts).filter(p=>near(w2,pts[p])&&!near(w,pts[p]));msg.push(r.k+' 닫으면 막힘: '+z.join(' '))}
 for(const b in d.bd){const[t,o,x,y,w,h,lv]=d.bd[b];let bad=0,land=0,tot=0,sea=0;for(let u=0;u<=w;u+=.5)for(let v=0;v<=h;v+=.5){tot++;const k=id(Math.round((x+u-x0)*2),Math.round((y1-y-v)*2));if(R[k]!=lv||edge(k))bad++;if(I[k]<1.4)sea++;if(S[k]<0)land++;}const f=land/tot;if(bad||sea||f<.15||f>.75)msg.push(`판 ${b}: 층 어긋남 ${bad} 바다 ${sea} 섬쪽 ${(f*100)|0}%`);
  for(const r of ramps)for(let u=0;u<=w;u+=1)for(let v=0;v<=h;v+=1)if(on(r,x+u,y+v,2.6)>=0){msg.push(`판 ${b}이 비탈 ${r.k}에 겹침`);u=99;break}
  for(const c in d.bd)if(c>b&&d.bd[c][1]!=o){const q=d.bd[c];let n2=0;for(let u=Math.max(x,q[2]);u<=Math.min(x+w,q[2]+q[4]);u++)for(let v=Math.max(y,q[3]);v<=Math.min(y+h,q[3]+q[5]);v++)if(si(n,u,v)<0)n2++;if(n2)msg.push(`판 ${b},${c} 섬쪽 겹침 ${n2}`)}}
 console.log('== '+n+'\n'+msg.join('\n'));
 const HC={F:[125,155,95]};const T={S:[255,238,85],R:[230,120,255],C:[85,187,255],I:[255,255,255],L:[255,85,34],B:[160,255,240],G:[150,110,60],V:[255,150,0]};
 for(let j=0;j<H;j++)for(let i=0;i<W;i++){const x=x0+i/s,y=y1-j/s,k=id(Math.min(NX-1,Math.round(i/s*2)),Math.min(NZ-1,Math.round(j/s*2)));let c=[70,110,135];const sk=S[k];if(I[k]>0){const h=R[k]=='F'?2.4:d.P[R[k]].h,q=(h-2.4)/9;c=[125+q*110,155-q*20,95-q*30];if(edge(k))c=[70,50,40]}
  if(sk>0)c=[c[0]*.6+30,c[1]*.6+40,c[2]*.6+90];if(Math.abs(sk)<.3)c=[60,110,255];if(I[k]>0&&!w1[k]&&sk<0)c=c.map(v=>v*.8);
  for(const r of ramps){const t=on(r,x,y,2.2);if(t>=0)c=t>.42&&t<.58?[255,0,255]:[255,170,60]}
  for(const b in d.bd){const[t,o,a,z,w,h]=d.bd[b];const u=x-a,v=y-z;if(u>=0&&v>=0&&u<=w&&v<=h&&(u<.4||v<.4||u>w-.5||v>h-.5||('tdhs'.indexOf(b[0])*2+ +b[1]>0&&u<1.6*+b[1]&&v>h-1.4&&u%1.6<1)))c=T[t]}
  for(const[p,q]of[[d.seat,[255,215,0]],[d.heart,[255,60,120]],[d.treasure,[90,255,255]]])if(p&&Math.hypot(x-p[0],y-p[1])<1.6)c=q;for(const q of cape)if(Math.hypot(x-q.stand[0],y-q.stand[1])<1.6)c=q.up?[255,120,0]:[0,60,160];
  {const B=M.S[n].b;if(M.line2(B,x,y)<8&&I[k]<4&&sk<0)c=[235,220,165]}
  if(Math.abs(x%10)<.12||Math.abs(y%10)<.12)c=c.map(v=>v*.85);for(let z=0;z<3;z++)buf[(j*W+i)*3+z]=Math.max(0,Math.min(255,c[z]))}
 fs.writeFileSync(__dirname+'/'+n+'.ppm',Buffer.concat([Buffer.from(`P6 ${W} ${H} 255\n`),buf]));}}
