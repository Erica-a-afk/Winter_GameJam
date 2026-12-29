// 위층에서 바닷가 층으로 뛰어내리는 턱을 고른다. 판과 받침 사이가 가장 짧아지는 벼랑이고, 이음매와 비탈과 물에서 떨어진 곳. node drop.js
const {L,si,inl,reg,W,H}=require('./draw.js'),{field,pts,board}=require('./walk.js');
const seg=(q,r)=>{const e=[r[4]-r[2],r[5]-r[3]],t=Math.max(-.2,Math.min(1.2,((q[0]-r[2])*e[0]+(q[1]-r[3])*e[1])/(e[0]**2+e[1]**2)));return Math.hypot(q[0]-r[2]-t*e[0],q[1]-r[3]-t*e[1])};
for(const n in L){const d=L[n],f=field(n),seat=[d.seat[0],d.seat[1]-2],S=f(seat);const near=(q,m)=>inl(n,...q)>4.5&&si(n,...q)<-2.6&&Object.values(d.seam).every(({at:[a,c]})=>Math.hypot(Math.max(0,a-q[0],q[0]-a-W),Math.max(0,c-q[1],q[1]-c-H))>2.4)&&Object.values(d.ramp).every(r=>seg(q,r)>4)&&d.ponds.every(([a,c,r])=>Math.hypot(q[0]-a,q[1]-c)>r+2.2)&&Object.values(d.shard).concat([d.heart]).concat(d.treasure?[d.treasure]:[]).every(s=>Math.hypot(q[0]-s[0],q[1]-s[1])>3)&&Math.hypot(q[0]-d.seat[0],q[1]-d.seat[1])>3.4&&d.brooks.every(([w,l])=>l.split(' ').every(p=>{const[a,b]=p.split(',').map(Number);return Math.hypot(q[0]-a,q[1]-b)>3.5}));
 for(const lv of['M','U','C']){const from=lv=='C'?[f(d.launch)]:board(n,lv=='M'?'b':'c').map(f),now=Math.min(...from.map(g=>g(seat)));const out=[];
  for(let x=-60;x<62;x+=1)for(let y=-40;y<40;y+=1)for(const[u,v]of[[1,0],[-1,0],[0,1],[0,-1]]){const hi=[x+u*2.6,y+v*2.6],lo=[x-u*2.6,y-v*2.6];if(reg(n,x+u,y+v)!=lv||reg(n,x-u,y-v)!='F'||reg(n,...hi)!=lv||reg(n,...lo)!='F'||!near(hi)||!near(lo))continue;
   // 턱이 벼랑과 나란하지 않게 양옆도 본다
   if([-2,2].some(s=>reg(n,hi[0]+v*s,hi[1]+u*s)!=lv||reg(n,lo[0]+v*s,lo[1]+u*s)!='F'))continue;const m=Math.min(...from.map(g=>g(hi)))+4+S(lo);if(m<1e5)out.push([m,hi,lo])}
  out.sort((a,b)=>a[0]-b[0]);console.log(n,lv+'→F','지금',now.toFixed(0),out[0]?'턱 '+out[0].map(q=>Array.isArray(q)?q.map(z=>z.toFixed(1)).join(','):q.toFixed(0)).join(' | '):'없음')}}
