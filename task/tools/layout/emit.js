// 배치와 판을 C# 데이터로 적는다
const {L}=require('./draw.js'),fs=require('fs');const tr=require('./trail.js'),W=require('./water.js');const f=v=>(Math.round(v*100)/100)+'f',V=p=>`V(${f(p[0])}, ${f(p[1])})`,VI=p=>`new Vector2Int(${p[0]}, ${p[1]})`;const T={P:'Plain',D:'Desert',R:'River',I:'Ice',V:'Volcano'},K={S:'Stones',B:'Blocks',G:'Logs',R:'Rails',C:'Water',V:'Lava',I:'Ice',L:'Slabs'};
let o='';for(const n in L){const d=L[n],p=JSON.parse(fs.readFileSync(__dirname+'/p_'+n+'.json'));o+=`            ["${n}"] = new IsleLayout\n            {\n                Seat = ${V(d.seat)}, Heart = ${V(d.heart)},${d.treasure?` Treasure = ${V(d.treasure)},`:''}\n                Land = new[] { ${(d.land||[]).map(a=>`new Vector3(${a.map(f).join(', ')})`).join(', ')} },\n                Levels = new[]\n                {\n`;
 o+=Object.keys(d.lv).map(k=>`                    new Level("${k}", ${f(d.lv[k][0])}, ${d.lv[k][1].split(' ').map(q=>V(q.split(',').map(Number))).join(', ')})`).join(',\n')+`\n                },\n                Steps = new[]\n                {\n`;
 o+=Object.entries(d.ramp).map(([k,r])=>`                    new Step("${k}", "${r[0]}", "${r[1]}", ${V([r[2],r[3]])}, ${V([r[4],r[5]])})`).join(',\n')+`\n                },\n                Boards = new[]\n                {\n`;
 o+=Object.entries(d.bd).map(([k,b])=>{const q=p[k];let s=`new Board("${k}", BoardKind.${K[b[0]]}, OrbTheme.${T[b[1]]}, "${b[6]}", new Rect(${[b[2],b[3],b[4],b[5]].map(f).join(', ')}))`,e=[];
  if(q.rows)e.push(`Rows = new[] { ${q.rows.map(r=>`"${r}"`).join(', ')} }`);if(q.seg)e.push(`Cells = new[] { ${q.seg.join(', ')} }`,`Spots = new[] { ${q.carts.map(VI).join(', ')} }`,`Goal = ${VI([6,q.ey])}`);if(q.cells)e.push(`Cells = new[] { ${q.cells.join(', ')} }`,`Spots = new[] { ${q.sinks.map(VI).join(', ')} }`);if(q.entry)e.push(`Start = ${VI(q.entry)}`);if(q.start)e.push(`Start = ${VI(q.start)}`,`Goal = ${VI(q.goal)}`);return `                    ${s.slice(0)} { ${e.join(', ')} }`}).join(',\n')+`\n                },\n                Trails = new[]\n                {\n`;
 o+=tr(n).out.map(t=>`                    new[] { ${t.map(V).join(', ')} }`).join(',\n')+`\n                },\n                Brooks = new[] { ${W[n].lines.map(([l,w])=>`new Brook(${f(w)}, ${l.split(' ').map(q=>V(q.split(',').map(Number))).join(', ')})`).join(', ')} },\n                Ponds = new[] { ${W[n].pools.filter(p=>p[2]).map(p=>`new Vector3(${p.map(f).join(', ')})`).join(', ')} }\n            },\n`.replace(/new\[\] \{  \}/,'new Brook[0]').replace(/new\[\] \{  \}/,'new Vector3[0]')}
const E=(process.argv[2]||__dirname+'/../../../Assets/_Members/PAP/Orbs/Editor')+'/';o=o.replace(/Ponds = new Brook\[0\]/g,'Ponds = new Vector3[0]');fs.writeFileSync(E+'Layouts.cs',`using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬 다섯의 층, 비탈, 판 마흔다섯, 길. task/tools/layout의 계산 도구가 적은 파일이라 손으로 고치지 않는다.
    /// 층 F는 바닷가의 낮은 땅이다. 비탈과 판은 이름으로 짝이 맞는다. 판 t1을 풀면 비탈 t1의 문이 열린다.
    /// </summary>
    public static class Layouts
    {
        public static readonly Dictionary<string, IsleLayout> All = new Dictionary<string, IsleLayout>
        {
${o}        };
    }
}
`);
// Sockets.cs의 조각 모양에 옮긴 점을 반영한다
const S=E+'Sockets.cs';let s=fs.readFileSync(S,'utf8');for(const n in L){const re=new RegExp('(\\["'+n+'"\\] = new\\[\\]\\n            \\{)([\\s\\S]*?)(\\n            \\})');s=s.replace(re,(m,a,b,c)=>{const ls=d=>`                ${d.o?'Outer':'Inner'}(${d.v.map(V).join(', ')})`;return a+'\n'+L[n].pieces.map(ls).join(',\n')+c})}fs.writeFileSync(S,s);console.log(o.length)
