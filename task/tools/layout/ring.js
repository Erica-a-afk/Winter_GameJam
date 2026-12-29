// 판을 풀 때 거북이가 서야 하는 판 둘레의 칸을 이음매마다 적는다. Walk.cs가 읽는다. node ring.js → ring_섬.txt (이음매;칸x;칸y;x;z)
const {L}=require('./draw.js'),{ground}=require('./gen.js'),fs=require('fs');
for(const n in L){const o=[];for(const k in L[n].seam){const{at:[X,Y],lv}=L[n].seam[k],g=ground(n,L[n],lv,1.6);for(let x=-1;x<8;x++)for(let y=-1;y<6;y++){if(x>=0&&y>=0&&x<7&&y<5)continue;const a=X+x*2+1,b=Y+y*2+1;if(g(a,b))o.push([k,x,y,a.toFixed(2),b.toFixed(2)].join(';'))}}fs.writeFileSync(__dirname+'/ring_'+n+'.txt',o.join('\n')+'\n');console.log(n,o.length)}
