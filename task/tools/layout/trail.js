// 길: 받침에서 비탈, 비탈 위에서 판·다음 비탈·보물·심장·던지는 곳까지. 1m 격자 A*
const {L,si,inl,reg,line2}=require('./draw.js');const M={line2};
function trails(n){const d=L[n],cape=d.cape;const X0=-98,Y0=-66,NX=196,NY=146,c=new Float32Array(NX*NY);const rs=Object.entries(d.ramp).map(([k,r])=>({k,a:[r[2],r[3]],b:[r[4],r[5]]}));
 const R=(x,y)=>{for(const q of cape)if(M.line2([q.root,q.tip],x,y)<(q.up?7:6))return q.up?'C':'F';return reg(n,x,y)};
 const lv=new Array(NX*NY);for(let j=0;j<NY;j++)for(let i=0;i<NX;i++)lv[j*NX+i]=R(X0+i,Y0+j);
 for(let j=0;j<NY;j++)for(let i=0;i<NX;i++){const x=X0+i,y=Y0+j,k=j*NX+i,l=inl(n,x,y);let v=1;if(l<1.6){c[k]=1e6;continue}const s=si(n,x,y);if(s>-1.6){c[k]=1e6;continue}if(s>-3)v+=3;if(l<4)v+=2;
  for(const b in d.bd){const q=d.bd[b],a=Math.hypot(Math.max(0,q[2]-x,x-q[2]-q[4]),Math.max(0,q[3]-y,y-q[3]-q[5]));if(a<.6)v+=14;else if(a<1.6)v+=4}
  for(const[a,b,r]of d.ponds)if(Math.hypot(x-a,y-b)<r+1.6)v=1e6;for(const[w,l]of d.brooks)if(line2(l.split(' ').map(q=>q.split(',').map(Number)),x,y)<w+1.6)v=1e6;for(const p of [d.heart])if(Math.hypot(x-p[0],y-p[1])<2.6)v+=20;
  let e=0;for(let a=-2;a<=2;a++)for(let b=-2;b<=2;b++){const z=k+a+b*NX;if(lv[z]!==undefined&&lv[z]!=lv[k])e=Math.max(e,3-Math.max(Math.abs(a),Math.abs(b)))}if(e==2)v=1e6;else if(e==1)v+=4;
  c[k]=v}
 for(const r of rs)for(let j=0;j<NY;j++)for(let i=0;i<NX;i++){const x=X0+i,y=Y0+j,e=[r.b[0]-r.a[0],r.b[1]-r.a[1]],l=Math.hypot(...e),t=((x-r.a[0])*e[0]+(y-r.a[1])*e[1])/l,s=Math.abs((x-r.a[0])*e[1]-(y-r.a[1])*e[0])/l;if(t>-1.5&&t<l+1.5&&s<3.4)c[j*NX+i]=s<1.1?(t>.5&&t<l-.5?1e6:1):1e6}
 const id=p=>Math.round(p[1]-Y0)*NX+Math.round(p[0]-X0),pt=k=>[k%NX+X0,(k/NX|0)+Y0];
 const run=(from,to)=>{const T=id(to),S0=from.map(id),D=new Map(S0.map(k=>[k,0])),P=new Map(),h=S0.map(k=>[0,k]);while(h.length){let m=0;for(let i=1;i<h.length;i++)if(h[i][0]<h[m][0])m=i;const[g,k]=h.splice(m,1)[0];if(g>D.get(k))continue;if(k==T)break;for(const[a,b,w]of[[1,0,1],[-1,0,1],[0,1,1],[0,-1,1],[1,1,1.42],[1,-1,1.42],[-1,1,1.42],[-1,-1,1.42]]){const z=k+a+b*NX;let v=c[z];if(!(v<1e5)){if(z==T||Math.hypot(...[0,1].map(q=>pt(z)[q]-to[q]))<2.6&&lv[z]==lv[T])v=6;else if(S0.some(s=>Math.hypot(pt(z)[0]-pt(s)[0],pt(z)[1]-pt(s)[1])<2.6))v=6;else continue}const ng=g+v*w*(used.has(z)?.35:1);if(ng<(D.get(z)??1e9)){D.set(z,ng);P.set(z,k);h.push([ng,z])}}}
  if(!P.has(T))return null;const r=[];for(let k=T;k!=null;k=P.get(k))r.push(k);r.reverse();for(const k of r)used.add(k);return r.map(pt)};
 const used=new Set(),out=[],bad=[];const simp=p=>{if(p.length<3)return p;let m=0,b=0;for(let i=1;i<p.length-1;i++){const q=M.line2([p[0],p[p.length-1]],...p[i]);if(q>m){m=q;b=i}}return m>.9?[...simp(p.slice(0,b+1)).slice(0,-1),...simp(p.slice(b))]:[p[0],p[p.length-1]]};
 const go=(a,b,name)=>{if(!a||!b)return;const p=run([a],b);if(!p){bad.push(name);return}const s=simp(p);s[0]=a;s[s.length-1]=b;out.push(s)};
 const seat=[d.seat[0],d.seat[1]-2.4],beach=d.b[0];go(beach,seat,'해변');for(const q of cape)if(!q.up)go(q.stand,seat,'받음'+q.to);
 const top={F:seat};const order=['g1','g2','g3','s'].map(k=>[k,d.ramp[k]]);let left=order;for(let z=0;z<9&&left.length;z++)left=left.filter(([k,r])=>{if(!top[r[0]])return true;go(top[r[0]],[r[2],r[3]],k);if(!top[r[1]])top[r[1]]=[r[4],r[5]];else go(top[r[1]],[r[4],r[5]],k+'위');return false});
 const RL=p=>R(p[0],p[1]);if(d.treasure)go(top[RL(d.treasure)],[d.treasure[0],d.treasure[1]-2],'보물');go(top.U,[d.heart[0],d.heart[1]-3],'심장');for(const q of cape)if(q.up)go(top[RL(q.stand)],q.stand,'던짐'+q.to);
 for(const b in d.shard)go(top[d.seam[b].lv],d.shard[b],'조각'+b);for(const b of['aP','bP','cP']){const q=d.bd[b];let best=null;for(let u=-1.5;u<=q[4]+1.5;u+=1)for(let v=-1.5;v<=q[5]+1.5;v+=1){if(u>-.9&&v>-.9&&u<q[4]+.9&&v<q[5]+.9)continue;const x=q[2]+u,y=q[3]+v,k=id([x,y]);if(c[k]<20&&lv[k]==q[6]){const m=Math.hypot(x-(top[q[6]]||seat)[0],y-(top[q[6]]||seat)[1]);if(!best||m<best[0])best=[m,[Math.round(x*2)/2,Math.round(y*2)/2]]}}if(best)go(top[q[6]],best[1],'판'+b);else bad.push('판앞'+b)}
 // 거북이가 끼기 쉬운 좁은 낮은 틈
 let slot={};const F=(x,y)=>lv[(y-Y0)*NX+x-X0];for(let x=-90;x<90;x++)for(let y=-60;y<74;y++){if(inl(n,x,y)<2||si(n,x,y)>-1)continue;const a=F(x,y);for(const[u,v]of[[1,0],[0,1]]){let p=0,q=0;while(p<4&&F(x+u*p,y+v*p)==a)p++;while(q<4&&F(x-u*q,y-v*q)==a)q++;if(p<4&&q<4&&p+q-1<=4){const k=a+' '+Math.round(x/8)*8+','+Math.round(y/8)*8;slot[k]=(slot[k]||0)+1}}}
 return{out,bad,slot}}
module.exports=trails;if(require.main===module)for(const n of process.argv.slice(2)){const t=trails(n);console.log(n,t.out.length,'길 / 못 이음:',t.bad.join(' '),'\n 틈',JSON.stringify(t.slot))}
