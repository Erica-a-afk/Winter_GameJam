// 섬의 장치와 구슬의 장치가 섞인 판을 만들고 푼다. 규칙은 MixYard.cs와 같다.
// 바닥 글자: ' ' 맨땅(거북이만), '.' 판석, 'i' 얼음, 'o' 용암 구덩이(밀어 넣으면 메워진다), '#' 바위, 'a'·'b' 물이나 용암이 닿으면 바뀌는 칸, 'G' 금받침, 'E' 거북이가 밟는 금판
// 판 하나: {pair, rows(아래에서 위로), stones:[[x,y]], carts:[[x,y]](첫째가 바위 수레), links:{}, plug:[x,y], tiles:[[x,y,links,turn]](첫째가 샘), sinks:[[x,y,region]]}
const D=[[0,1],[1,0],[0,-1],[-1,0]],K=(x,y)=>x+','+y,rot=(l,k)=>((l<<k)|(l>>(4-k)))&15;
const After={RI:'i',IV:'i',RV:'.'};
function make(b,free){const W=7,H=5,m=2,TW=W+4,TH=H+4,id=(x,y)=>(y+m)*TW+x+m,N=TW*TH,cell=new Array(N).fill('#'),ground=new Uint8Array(N);
 for(let y=-m;y<H+m;y++)for(let x=-m;x<W+m;x++){const n=x>=0&&y>=0&&x<W&&y<H;cell[id(x,y)]=n?b.rows[y][x]:free(x,y)?'~':'#'}
 const o=[TW,1,-TW,-1],rail=new Int8Array(N).fill(-1);for(const k in b.links||{}){const[x,y]=k.split(',').map(Number);rail[id(x,y)]=b.links[k]}
 const plug=b.plug?id(...b.plug):-1,tl=(b.tiles||[]).map(t=>({c:id(t[0],t[1]),l:t[2],t:t[3]})),tm=new Map(tl.map((t,i)=>[t.c,i])),sk=(b.sinks||[]).map(s=>({c:id(s[0],s[1]),r:s[2]||''})),turn=tl.map((t,i)=>i).filter(i=>tl[i].t);
 const pits=[],goals=[],plate=[];cell.forEach((c,i)=>{if(c=='o')pits.push(i);if(c=='G')goals.push(i);if(c=='E')plate.push(i)});
 const nc=(b.carts||[]).length,start={p:[...(b.carts||[]),...(b.stones||[])].map(q=>id(...q)),f:0,t:turn.map(()=>0),r:'',k:0};
 const at=(s,c)=>{const v=cell[c];if(v=='o'){const i=pits.indexOf(c);return s.f>>i&1?'.':'o'}if(v=='a'||v=='b')return s.r.includes(v)?After[b.pair]:'x';return v};
 const solid=c=>c==plug||tm.has(c)&&(tl[tm.get(c)].t||tm.get(c)==0);
 const flow=s=>{if(!tl.length)return{leak:0,wet:new Set()};const L=tl.map((t,i)=>t.t?rot(t.l,s.t[turn.indexOf(i)]):t.l),wet=new Set([tl[0].c]),q=[0];let leak=0;while(q.length){const i=q.pop();for(let d=0;d<4;d++)if(L[i]>>d&1){const n=tl[i].c+o[d];if(s.p.includes(n)&&tm.has(n))continue;const j=tm.get(n);if(j==null||!(L[j]>>(d+2)%4&1)){if(i&&!sk.some(z=>z.c==tl[i].c))leak++;continue}if(!wet.has(n)){wet.add(n);q.push(j)}}}return{leak,wet}};
 const reach=(s,from)=>{const v=new Uint8Array(N);const ok=c=>{const z=at(s,c);return z!='#'&&z!='o'&&z!='x'&&!solid(c)&&!s.p.includes(c)};const q=[from];v[from]=1;let mn=from;while(q.length){const c=q.pop();if(c<mn)mn=c;for(const e of o){const n=c+e;if(n<0||n>=N||Math.abs(n%TW-c%TW)>1||v[n]||!ok(n))continue;v[n]=1;q.push(n)}}return[v,mn]};
 const latch=s=>{if(!sk.some(z=>z.r))return s;const f=flow(s);if(!f.leak)for(const z of sk)if(z.r&&f.wet.has(z.c)&&!s.r.includes(z.r))s.r+=z.r;return s};
 const inb=c=>{const x=c%TW-m,y=(c/TW|0)-m;return x>=0&&y>=0&&x<W&&y<H};
 // 밀기. 바뀐 상태나 null
 const push=(s,j,d)=>{let c=s.p[j],w=d,n=0,sunk=false,win=false,slid=0;const other=q=>s.p.some((a,z)=>z!=j&&a==q);
  if(j>=nc){for(;;){const e=c+o[w];if(!inb(e)||other(e)||solid(e))break;const z=at(s,e);if(!'.iGEo'.includes(z))break;c=e;n++;if(z=='o'){sunk=true;break}if(z!='i')break;slid++}}
  else for(let i=0;i<60;i++){const L=rail[c],ice=at(s,c)=='i'&&L<0;if(!ice&&!(L>=0&&L>>w&1)){if(!n)break;let t=-1;for(let k=0;k<4;k++){if(k%2==w%2||!(L>>k&1))continue;t=L>>(k+2)%4&1?-1:k;break}if(t<0)break;w=t}
   const e=c+o[w];if(e==plug){if(!j)win=true;break}if(!inb(e)||other(e)||solid(e))break;const z=at(s,e);if(z=='o'){if(!j)break;c=e;n++;sunk=true;break}if(rail[e]>=0?!(rail[e]>>(w+2)%4&1):z!='i')break;c=e;n++;if(rail[e]<0)slid++}
  if(!n&&!win)return null;const t={p:s.p.slice(),f:s.f,t:s.t,r:s.r,win,sunk,slid,n};t.p[j]=sunk?-1:c;if(sunk)t.f|=1<<pits.indexOf(c);return t};
 const won=(s,v)=>{if(plug>=0)return s.win;if(goals.length)return goals.every(g=>s.p.slice(nc).includes(g));if(plate.length)return plate.some(e=>v[e]);const f=flow(s);return!f.leak&&sk.every(z=>f.wet.has(z.c))};
 const comps=()=>{const s=latch({...start});let best=-1,most=0;const seen=new Uint8Array(N);for(let c=0;c<N;c++)if(cell[c]=='~'&&!seen[c]){const[v]=reach(s,c);let n=0;v.forEach((q,i)=>{if(q){seen[i]=1;n++}});if(n>most){most=n;best=c}}return best};
 function solve(cap=20000,ban=''){const from=comps();if(from<0)return null;const s0=latch({...start,k:from,d:0});const key=(s,mn)=>s.p.slice(0,1).concat(s.p.slice(1,nc).sort(),s.p.slice(nc).sort()).join()+'|'+s.f+'|'+s.t.join('')+'|'+s.r+'|'+mn;let[v,mn]=reach(s0,from);if(won(s0,v))return{d:0,path:[],s:[]};const q=[s0],seen=new Set([key(s0,mn)]);
  for(let i=0;i<q.length&&q.length<cap;i++){const s=q[i],[v]=reach(s,s.k);const next=[];
   s.p.forEach((c,j)=>{if(c<0||ban.includes(j<nc?'C':'S'))return;for(let d=0;d<4;d++){if(!v[c-o[d]])continue;const t=push(s,j,d);if(!t)continue;t.k=j>=nc&&!t.slid?c:c-o[d];next.push([t,(j<nc?'C':'S')+j+'NESW'[d]])}});
   if(!ban.includes('T'))turn.forEach((ti,z)=>{const c=tl[ti].c;const e=o.find(e=>v[c+e]);if(e==null)return;const t={p:s.p,f:s.f,t:s.t.slice(),r:s.r,k:c+e};t.t[z]=(t.t[z]+1)%4;next.push([t,'T'+z])});
   for(const[t,m]of next){latch(t);t.d=s.d+1;t.b=s;t.m=m;const[v2,mn2]=reach(t,t.k);if(won(t,v2)){const path=[],ss=[];for(let k=t;k.b;k=k.b){path.push(k.m);ss.push(k)}return{d:t.d,path:path.reverse(),s:ss.reverse(),n:q.length}}const k=key(t,mn2);if(seen.has(k))continue;seen.add(k);q.push(t)}}return null}
 function traps(cap=4000){const from=comps();const s0=latch({...start,k:from,d:0}),q=[s0],seen=new Set();for(let i=0;i<q.length&&i<cap;i++){const s=q[i],[v,mn]=reach(s,s.k);if(!v[from])return true;const k=s.p.slice(0,1).concat(s.p.slice(1,nc).sort(),s.p.slice(nc).sort()).join()+'|'+s.f+'|'+s.t.join('')+'|'+s.r+'|'+mn;if(seen.has(k))continue;seen.add(k);
   s.p.forEach((c,j)=>{if(c<0)return;for(let d=0;d<4;d++){if(!v[c-o[d]])continue;const t=push(s,j,d);if(!t||t.win)continue;t.k=j>=nc&&!t.slid?c:c-o[d];latch(t);q.push(t)}});
   turn.forEach((ti,z)=>{const c=tl[ti].c;const e=o.find(e=>v[c+e]);if(e==null)return;const t={p:s.p,f:s.f,t:s.t.slice(),r:s.r,k:c+e};t.t[z]=(t.t[z]+1)%4;latch(t);q.push(t)})}return false}
 return{solve,flow,start,traps}}
module.exports={make,D,K,rot,After};
