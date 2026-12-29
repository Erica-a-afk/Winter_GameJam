// 선돌: 판석 위에서만 한 칸씩 밀린다. 받침에 들면 굳는다
let sd=+process.argv[2]||1;const R=()=>{sd=(sd*1103515245+12345)&0x7fffffff;return sd/0x7fffffff},ri=n=>Math.floor(R()*n);
const D=[[0,1],[1,0],[0,-1],[-1,0]];
function solve(W,H,floor,pillar,stones,goals,cap){ // key by stones(sorted, locked if on goal)+turtle region min
 const M=2,TW=W+2*M,TH=H+2*M,id=(x,y)=>(y+M)*TW+x+M;const isF=(x,y)=>x>=0&&y>=0&&x<W&&y<H&&floor[y][x];
 const G=new Set(goals.map(g=>id(...g))),P=new Set(pillar.map(g=>id(...g)));
 const reach=(st,t)=>{const s=new Set(st),seen=new Uint8Array(TW*TH),q=[t];seen[t]=1;let m=t;while(q.length){const c=q.pop();if(c<m)m=c;const x=c%TW,y=(c/TW)|0;for(const[dx,dy]of D){const a=x+dx,b=y+dy;if(a<0||b<0||a>=TW||b>=TH)continue;const n=b*TW+a;if(seen[n]||s.has(n)||P.has(n))continue;seen[n]=1;q.push(n)}}return[seen,m]};
 let st=stones.map(s=>id(...s)).sort((a,b)=>a-b),t=id(-2,-2);let[r,m]=reach(st,t);
 let q=[{st,t,d:0,p:null,mv:null}],seen=new Set([st+"|"+m]);let i=0;
 while(i<q.length&&q.length<cap){const n=q[i++];if(n.st.every(s=>G.has(s))){const o=[];for(let k=n;k.mv;k=k.p)o.push(k.mv);return{d:n.d,path:o.reverse(),states:q.length}}
  const[re]=reach(n.st,n.t);
  for(const s of n.st){if(G.has(s))continue;const x=s%TW-M,y=((s/TW)|0)-M;for(const[dx,dy]of D){const b=id(x-dx,y-dy);if(!re[b])continue;if(!isF(x+dx,y+dy))continue;const to=id(x+dx,y+dy);if(n.st.includes(to)||P.has(to))continue;
   const ns=n.st.map(v=>v==s?to:v).sort((a,b)=>a-b);const[,mm]=reach(ns,s);const k=ns+"|"+mm;if(seen.has(k))continue;seen.add(k);q.push({st:ns,t:s,d:n.d+1,p:n,mv:[x,y,dx,dy]})}}}
 return null}
function gen(W,H,ns,holes,pil,lo,hi,tries){let best=null;for(let k=0;k<tries;k++){const f=[...Array(H)].map(()=>Array(W).fill(1));const pick=()=>[ri(W),ri(H)];for(let i=0;i<holes;i++){const[x,y]=pick();f[y][x]=0}
 const cells=[];f.forEach((r,y)=>r.forEach((v,x)=>v&&cells.push([x,y])));const take=()=>cells.splice(ri(cells.length),1)[0];const p=[...Array(pil)].map(take),g=[...Array(ns)].map(take),s=[...Array(ns)].map(take);if(!s[ns-1])continue;
 const r=solve(W,H,f,p,s,g,40000);if(!r||r.d<lo||r.d>hi)continue;
 // 방향이 많이 바뀔수록 재미있다
 let turns=0;for(let i=1;i<r.path.length;i++)if(r.path[i][2]!=r.path[i-1][2]||r.path[i][3]!=r.path[i-1][3])turns++;const sc=turns*2-r.d*0.6;if(!best||sc>best.sc)best={sc,turns,d:r.d,f,p,g,s,path:r.path}}
 return best}
function show(b,W,H){for(let y=H-1;y>=0;y--)console.log([...Array(W)].map((_,x)=>{const q=l=>l.some(a=>a[0]==x&&a[1]==y);return q(b.p)?"P":q(b.g)?"G":q(b.s)?"S":b.f[y][x]?".":" "}).join(" "));console.log("pushes",b.d,"turns",b.turns,b.path.map(m=>m[0]+","+m[1]+"ESNW"["1,0|0,-1|0,1|-1,0".split("|").indexOf(m[2]+","+m[3])]).join(" "))}
module.exports={solve,show};
if(require.main===module){for(const[W,H,ns,h,p,lo,hi,t]of[[5,4,1,6,1,6,11,6000],[5,4,2,6,1,9,16,4000],[6,5,3,8,2,16,28,1500]]){const b=gen(W,H,ns,h,p,lo,hi,t);console.log("---",W,H,ns);b?show(b,W,H):console.log("none")}}
