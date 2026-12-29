// 섬 바탕 땅과 조각 외곽선. 땅의 모양 계산은 IslandPlan.Inland, Socket.Inside와 같다
const B=require('./base.json');const S={};for(const n in B.land)S[n]={land:B.land[n],b:B.beach[n]};const P=B.places,X=B.straits;
function line2(L,x,y){let d=1e9;for(let i=1;i<L.length;i++){const a=L[i-1],b=L[i],e=[b[0]-a[0],b[1]-a[1]],t=Math.max(0,Math.min(1,((x-a[0])*e[0]+(y-a[1])*e[1])/(e[0]**2+e[1]**2||1)));d=Math.min(d,Math.hypot(x-a[0]-t*e[0],y-a[1]-t*e[1]))}return d}
const inl=(n,x,y)=>{let v=-1e9;for(const b of S[n].land){const d=b[2]-Math.hypot(x-b[0],y-b[1]);if(v<-1e8){v=d;continue}const h=Math.max(4-Math.abs(v-d),0)/4;v=Math.max(v,d)+h*h}return v};
function smooth(v){const r=[],n=v.length;for(let i=0;i<n;i++){const a=v[(i+n-1)%n],b=v[i],c=v[(i+1)%n],d=v[(i+2)%n];for(let k=0;k<5;k++){const t=k/5,f=j=>.5*(2*b[j]+(c[j]-a[j])*t+(2*a[j]-5*b[j]+4*c[j]-d[j])*t*t+(3*b[j]-a[j]-3*c[j]+d[j])*t*t*t);r.push([f(0),f(1)])}}return r}
const ins=(L,x,y)=>{let c=false;for(let i=0,j=L.length-1;i<L.length;j=i++){const a=L[i],b=L[j];if((a[1]>y)!=(b[1]>y)&&x<(b[0]-a[0])*(y-a[1])/(b[1]-a[1])+a[0])c=!c}const d=line2([...L,L[0]],x,y);return c?d:-d};
module.exports={S,P,X,raw:B.raw,inl,line2,ins,smooth};
