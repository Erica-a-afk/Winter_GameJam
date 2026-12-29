// 어떤 차례로 풀고 던져도 막히지 않는지 마구잡이로 놀아 보며 살핀다. 섬의 모양과 판이 여는 것은 layout/lay.js와 layout/locks.js에서 읽는다.
// 저장소 맨 위에서: node task/tools/flow.js (뒤에 아무 글자나 붙이면 가장 빠른 길도 적는다). 15초쯤 걸린다.
const {L,R}=require('./layout/draw.js'),Q=require('./layout/locks.js'),O='PDRIV',K=['평야','사막','강','얼음','화산'];
// 판 비트 75. 상태: [bits, seats[5] = 섬 번호 또는 -1]
const boards=[],id={};R.forEach((n,i)=>{for(const k of'abc')for(const o of O){id[i+k+o]=boards.length;boards.push({i,k,o:O.indexOf(o),key:k+o,opens:Q[n][k+o]||'shard',bit:1n<<BigInt(boards.length)})}});
const has=(s,i,name)=>{const b=boards.find(b=>b.i==i&&b.opens==name);return !!(s&b.bit)};
const shard=(s,i,k)=>boards.filter(b=>b.i==i&&b.k==k&&b.opens=='shard'&&s&b.bit).length>=Q.Need;
const memo=new Map(),lv=(i,s)=>{const m=['g1','g2','g3','s'].map(g=>has(s,i,g)),key=i+m.join();if(memo.has(key))return memo.get(key);const g=new Set(['F']);for(let z=0;z<4;z++)['g1','g2','g3','s'].forEach((q,j)=>{if(!m[j])return;const[a,b]=L[R[i]].ramp[q];if(g.has(a)!=g.has(b)){g.add(a);g.add(b)}});memo.set(key,g);return g};
const end=([s,at])=>[0,1,2,3,4].every(i=>'abc'.split('').every(k=>shard(s,i,k)))&&new Set(at).size==5&&!at.includes(-1);
const step=([s,at])=>{const out=[];for(const b of boards)if(!(s&b.bit)&&at[b.o]==b.i&&lv(b.i,s).has(L[R[b.i]].seam[b.k].lv))out.push([[s|b.bit,at],K[b.i]+'+'+K[b.o]+' '+b.k+'→'+b.opens]);
 for(let i=1;i<5;i++)if(at[i]<0&&has(s,i,'orb')&&lv(i,s).has('M')){const a=at.slice();a[i]=i;out.push([[s,a],K[i]+' 구슬 얻음'])}
 at.forEach((i,o)=>{if(i<0)return;for(const to of[(i+1)%5,(i+4)%5]){const a=at.slice();a[o]=to;out.push([[s,a],K[o]+' 구슬 던짐 '+K[i]+'→'+K[to]])}});return out};
// 푸는 것은 아무것도 막지 않는다. 그래서 풀 수 있는 것을 다 푼 뒤의 상태로 줄여 구슬 자리만 살핀다
const settle=s=>{for(;;){const m=step(s).find(m=>!m[1].includes('던짐'));if(!m)return s;s=m[0]}};
const all=(1n<<75n)-1n,sure=new Map();
const reach=s0=>{let s=settle(s0);for(let z=0;z<200;z++){if(end(s)||s[0]==all&&!s[1].includes(-1))return true;const seen=new Set([s[1].join()]),q=[s];let nx=null;for(let h=0;h<q.length&&!nx;h++)for(const[n]of step(q[h])){const t=settle(n);if(t[0]!=s[0]||t[1].filter(x=>x<0).length<s[1].filter(x=>x<0).length||end(t)){nx=t;break}const k=t[1].join();if(!seen.has(k)){seen.add(k);q.push(t)}}if(!nx)return false;s=nx}return false};
let sd=3;const rnd=n=>{sd=(sd*1103515245+12345)&0x7fffffff;return (sd>>8)%n};let bad=0,n=0;const T=Date.now()+15000,start=[0n,[0,-1,-1,-1,-1]];
while(Date.now()<T){let s=start;for(let z=5+rnd(150);z--;){let m=step(s);if(!m.length){bad++;console.log('멈춤');break}if(rnd(3)==0){const t=m.filter(q=>q[1].includes('던짐'));if(t.length)m=t}s=m[rnd(m.length)][0]}n++;if(!reach(s)){bad++;if(bad<4)console.log('막힘',s[1],boards.filter(b=>s[0]&b.bit).map(b=>b.i+b.key).join(' '))}}
console.log('놀아 본 상태',n,'막힘',bad);
// 욕심껏 가 보는 길: 새로 여는 것이 있는 데까지 가장 적게 던진다
let s=start,log=[],th=0;const need=b=>b.opens!='shard'||!shard(s[0],b.i,b.k);
for(let z=0;z<500&&!end(s);z++){const m=step(s).find(m=>!m[1].includes('던짐')&&(m[1].includes('얻음')||need(boards.find(b=>b.bit==(m[0][0]^s[0])))));if(m){log.push(m[1]);s=m[0];continue}
 const seen=new Set([s[1].join()]),q=[{s,p:[]}];let g=null;for(let h=0;h<q.length&&!g;h++)for(const[t,x]of step(q[h].s)){if(!x.includes('던짐'))continue;const p=[...q[h].p,x];if(end(t)||step(t).some(m=>m[1].includes('얻음')||!m[1].includes('던짐')&&need(boards.find(b=>b.bit==(m[0][0]^t[0]))))){g={s:t,p};break}const k=t[1].join();if(!seen.has(k)){seen.add(k);q.push({s:t,p})}}if(!g){console.log('끝에 못 감');break}log.push(...g.p);s=g.s}
th=log.filter(x=>x.includes('던짐')).length;console.log('판',log.length-th-4,'던지기',th);if(process.argv[2])console.log(log.join('\n'));process.exitCode=bad?1:0;
