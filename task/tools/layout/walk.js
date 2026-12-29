// 기믹 사이를 실제로 걷는 거리(m)와 시간. 구슬을 꽂고 문을 모두 연 섬에서 1m 격자로 잰다. node walk.js [섬]
const {L,si,inl,reg,line2,W,H}=require('./draw.js'),Speed=4.6;
function field(n){const d=L[n],X0=-98,Y0=-70,NX=196,NY=150,lv=new Array(NX*NY),ok=new Uint8Array(NX*NY);const R=(x,y)=>{for(const q of d.cape)if(line2([q.root,q.tip],x,y)<(q.up?7:6))return q.up?'C':'F';return reg(n,x,y)};
 const rs=Object.values(d.ramp).map(r=>({a:[r[2],r[3]],b:[r[4],r[5]]}));
 for(let j=0;j<NY;j++)for(let i=0;i<NX;i++)lv[j*NX+i]=R(X0+i,Y0+j);
 for(let j=0;j<NY;j++)for(let i=0;i<NX;i++){const x=X0+i,y=Y0+j,k=j*NX+i;let v=inl(n,x,y)>1;for(const[a,b,r]of d.ponds)if(Math.hypot(x-a,y-b)<r)v=false;for(const m of[1,NX])if(lv[k+m]!==undefined&&lv[k+m]!=lv[k])v=false;for(const r of rs){const e=[r.b[0]-r.a[0],r.b[1]-r.a[1]],l=Math.hypot(...e),t=((x-r.a[0])*e[0]+(y-r.a[1])*e[1])/l,s=Math.abs((x-r.a[0])*e[1]-(y-r.a[1])*e[0])/l;if(t>-1.5&&t<l+1.5&&s<3)v=s<2}
  for(const k2 in d.seam){const[a,b]=d.seam[k2].at;if(x>a+.6&&x<a+W-.6&&y>b+.6&&y<b+H-.6)v=false}ok[k]=v}
 const id=p=>Math.round(p[1]-Y0)*NX+Math.round(p[0]-X0),snap=p=>{let b=-1,m=9;for(let r=-4;r<=4;r++)for(let s=-4;s<=4;s++){const q=id([p[0]+r,p[1]+s]),t=Math.hypot(r,s);if(ok[q]&&t<m){m=t;b=q}}return b};
 return p=>{const D=new Float64Array(NX*NY).fill(1e9),s=snap(p),q=[[0,s]];D[s]=0;while(q.length){q.sort((a,b)=>b[0]-a[0]);const[g,k]=q.pop();if(g>D[k])continue;for(const[o,w]of[[1,1],[-1,1],[NX,1],[-NX,1],[NX+1,1.414],[NX-1,1.414],[-NX+1,1.414],[-NX-1,1.414]]){const z=k+o;if(ok[z]&&g+w<D[z]-1e-3){D[z]=g+w;q.push([g+w,z])}}}return t=>D[snap(t)]}}
const pts=n=>{const d=L[n],o={받침:[d.seat[0],d.seat[1]-2]};for(const c of d.cape)o[c.up?'던짐':'받음']=c.stand;for(const k in d.seam){const[x,y]=d.seam[k].at,m=[x+W/2,y+H/2];o['판'+k]=m}if(d.treasure)o.보물=d.treasure;o.해변=d.b[0];o.심장=[d.heart[0],d.heart[1]-3];return o};
function board(n,k){const[x,y]=L[n].seam[k].at,r=[];for(let a=0;a<=W;a+=2)r.push([x+a,y-1],[x+a,y+H+1]);for(let b=0;b<=H;b+=2)r.push([x-1,y+b],[x+W+1,y+b]);return r}
module.exports={field,pts,board};
if(require.main===module)for(const n of process.argv[2]?[process.argv[2]]:Object.keys(L)){const p=pts(n),f=field(n),g={},to=(a,b)=>{const s=b[0]=='판'?board(n,b[1]):[p[b]];g[a]??=a[0]=='판'?board(n,a[1]).map(f):[f(p[a])];return Math.min(...g[a].flatMap(h=>s.map(h)))};
 const show=[['받음','받침'],['받침','판a'],['판a','판b'],['판b','보물'],['보물','받침'],['받침','판b'],['받침','판c'],['판b','던짐'],['받침','던짐'],['판c','심장'],['받침','심장'],['판b','판c'],['해변','받침'],['판a','판c']];console.log(n+': '+show.filter(([a,b])=>p[a]&&p[b]).map(([a,b])=>{const m=to(a,b);return a+'→'+b+' '+m.toFixed(0)+'m('+(m/Speed).toFixed(0)+'초)'}).join(', '))}
