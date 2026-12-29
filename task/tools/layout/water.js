// 물길과 못이 조각·판·비탈을 비키는지
const {L,M,si,inl,reg}=require('./draw.js');
const W=module.exports={
Plain:{lines:[['16,48 16.6,43.5 17,37 17,30',1.3]],pools:[[17,28.5,2.6],[4,-7,8.5]]},
Desert:{lines:[],pools:[[24,-24,5]]},
River:{lines:[['-17,29 -15.8,24.5 -16.4,20 -18.8,15.6 -19.4,11.6 -17.8,7 -16.2,2 -16.2,-4 -15.2,-9.6 -14,-14.6 -15,-19.6 -17,-23.4 -17.9,-27.6 -18,-32.6',1.7],['32.4,21 32,15.5 31.5,12',1.1]],pools:[[32,12,2]]},
Ice:{lines:[],pools:[]},
Volcano:{lines:[['3,45 11,42 18,41 22,46 25,56 27,68',1.8]],pools:[]}};
if(require.main===module)for(const n in W){const d=L[n];console.log('==',n);const near=(x,y)=>{const o=[];let b=9;for(const k in d.bd){const q=d.bd[k],a=Math.hypot(Math.max(0,q[2]-x,x-q[2]-q[4]),Math.max(0,q[3]-y,y-q[3]-q[5]));if(a<b){b=a;o[0]=k+' '+a.toFixed(1)}}let c=9;for(const k in d.ramp){const r=d.ramp[k],a=M.line2([[r[2],r[3]],[r[4],r[5]]],x,y);if(a<c){c=a;o[1]=k+' '+a.toFixed(1)}}return o.join(' / ')};
 for(const[l,w]of W[n].lines){const p=l.split(' ').map(q=>q.split(',').map(Number));for(let i=0;i<p.length-1;i++)for(let t=0;t<1;t+=.25){const x=p[i][0]+(p[i+1][0]-p[i][0])*t,y=p[i][1]+(p[i+1][1]-p[i][1])*t;console.log(x.toFixed(1),y.toFixed(1),reg(n,x,y),'조각',si(n,x,y).toFixed(1),'땅',inl(n,x,y).toFixed(1),near(x,y))}}
 for(const[x,y,r]of W[n].pools)console.log('못',x,y,r,reg(n,x,y),'조각',si(n,x,y).toFixed(1),near(x,y),'가장자리층',[0,1,2,3,4,5,6,7].map(a=>reg(n,x+Math.cos(a*.785)*(r+1),y+Math.sin(a*.785)*(r+1))).join(''))}
