// 구슬 빛깔이 해협에서 끊기도록 OrbMood.cs의 Centers 값을 구하고 확인한다. 저장소 맨 위에서: node task/tools/mood.js [write]
// Straits.cs의 섬 자리나 Sockets.cs의 조각을 바꾸면 다시 돌린다. write를 붙이면 OrbMood.cs에 바로 적는다.
//
// 셰이더는 |p - 기준점|² - 무게가 가장 작은 기준점의 섬 빛깔을 쓴다. 섬마다 기준점이 셋이라 경계가 꺾일 수 있고,
// 섬 밖으로 뻗은 조각까지 제 섬의 빛깔에 들어간다. 섬과 조각을 덮는 점들을 뿌려 두고, 제 섬으로 잡히도록 조금씩 옮겨 가며 맞춘다.
const fs = require("fs"), Dir = "Assets/_Members/PAP/Orbs/", Mood = Dir + "Scripts/OrbMood.cs";
const HalfGap = 1.7, TipRadius = 6.6, NeckRadius = 6; // Straits.cs와 같다
const Per = 3, Margin = 60, Enough = 60; // 점이 조각 끝에 걸치는 몇 ㎡는 봐준다
const names = ["Plain", "Desert", "River", "Ice", "Volcano"], text = fs.readFileSync(Dir + "Editor/Straits.cs", "utf8"), shapes = fs.readFileSync(Dir + "Editor/Sockets.cs", "utf8"), layouts = fs.readFileSync(Dir + "Editor/Layouts.cs", "utf8"), place = {};
for (const m of text.matchAll(/\["(\w+)"\] = V\((-?[\d.]+)f, (-?[\d.]+)f\)/g)) place[m[1]] = [+m[2], +m[3]];
const straits = [...text.matchAll(/From = "(\w+)", Launch = V\((-?[\d.]+)f, (-?[\d.]+)f\), To = "(\w+)", Nest = V\((-?[\d.]+)f, (-?[\d.]+)f\)/g)].map(m => ({ a: m[1], from: [place[m[1]][0] + +m[2], place[m[1]][1] + +m[3]], b: m[4], to: [place[m[4]][0] + +m[5], place[m[4]][1] + +m[6]] }));
if (names.some(n => !place[n]) || !straits.length) throw "Straits.cs의 모양이 바뀌어 읽지 못했다";
const points = s => [...s.matchAll(/V\((-?[\d.]+)f, (-?[\d.]+)f\)/g)].map(m => [+m[1], +m[2]]);
const inside = (l, x, z) => { let on = false; for (let i = 0, j = l.length - 1; i < l.length; j = i++) if (l[i][1] > z !== l[j][1] > z && x < (l[j][0] - l[i][0]) * (z - l[i][1]) / (l[j][1] - l[i][1]) + l[i][0]) on = !on; return on; };

// 섬마다 땅과 곶과 바깥 조각을 2m 간격의 점으로 덮는다
const dots = [];
names.forEach((name, isle) => {
  const source = fs.readFileSync(Dir + "Editor/" + name + "Isle.cs", "utf8"), start = source.indexOf("Land = new[]");
  const land = [...source.slice(start, source.indexOf("BeachIn", start)).matchAll(/new Vector3\((-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f\)/g)].map(m => [+m[1], +m[2], +m[3]]);
  // 판과 층을 받치려고 Layouts.cs에서 더한 땅
  const more = layouts.slice(layouts.indexOf(`["${name}"]`)).split("\n").find(l => l.trim().startsWith("Land ="));
  land.push(...[...more.matchAll(/new Vector3\((-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f\)/g)].map(m => [+m[1], +m[2], +m[3]]));
  for (const s of straits) {
    if (s.a !== name && s.b !== name) continue;
    const root = s.a === name ? s.from : s.to, other = s.a === name ? s.to : s.from, long = Math.hypot(other[0] - root[0], other[1] - root[1]);
    for (let k = 0; k <= 10; k++) { const t = (0.5 - (HalfGap + TipRadius) / long) * k / 10; land.push([0, 1].map(j => root[j] + (other[j] - root[j]) * t - place[name][j]).concat(k === 10 ? TipRadius : NeckRadius)); }
  }
  const head = shapes.indexOf(`["${name}"] = new[]`), pieces = shapes.slice(head, shapes.indexOf("\n            }", head)).split("\n").filter(l => l.trim().startsWith("Outer(")).map(points);
  if (!pieces.length) throw "Sockets.cs의 모양이 바뀌어 읽지 못했다";
  for (let x = -110; x <= 110; x += 2) for (let z = -90; z <= 90; z += 2)
    if (land.some(c => (x - c[0]) ** 2 + (z - c[1]) ** 2 < c[2] ** 2) || pieces.some(l => inside(l, x, z))) dots.push([x + place[name][0], z + place[name][1], isle]);
});

function pick(sites, x, z, only = -1, skip = -1) {
  let best = -1, low = Infinity;
  for (let i = 0; i < sites.length; i++) {
    const isle = i / Per | 0; if (only >= 0 && isle !== only || isle === skip) continue;
    const s = sites[i], v = (x - s[0]) ** 2 + (z - s[1]) ** 2 - s[2]; if (v < low) { low = v; best = i; }
  }
  return [best, low];
}

function solve() {
  const sites = [];
  for (const name of names) for (let k = 0; k < Per; k++) sites.push([place[name][0] + [0, -42, 42][k], place[name][1] + 2, 0]);
  for (let round = 0; round < 1500; round++) {
    const step = 0.6 / (1 + round / 250), push = sites.map(() => [0, 0, 0]); let wrong = 0;
    for (const [x, z, isle] of dots) {
      const [own, a] = pick(sites, x, z, isle), [other, b] = pick(sites, x, z, -1, isle);
      if (b - a > Margin) continue;
      wrong++;
      for (const [i, sign] of [[own, 1], [other, -1]]) { push[i][0] += sign * (x - sites[i][0]) * 0.02; push[i][1] += sign * (z - sites[i][1]) * 0.02; push[i][2] += sign * 3; }
    }
    if (!wrong) break;
    sites.forEach((s, i) => { for (let j = 0; j < 3; j++) s[j] += Math.max(-(j < 2 ? 3 : 200), Math.min(j < 2 ? 3 : 200, push[i][j] * step)); });
  }
  return sites.map((s, i) => { const at = place[names[i / Per | 0]]; return [+(s[0] - at[0]).toFixed(1), +(s[1] - at[1]).toFixed(1), +s[2].toFixed(1)]; });
}

function check(list) {
  const sites = list.map((s, i) => { const at = place[names[i / Per | 0]]; return [s[0] + at[0], s[1] + at[1], s[2]]; }), lost = {}; let wrong = 0;
  for (const [x, z, isle] of dots) { const got = pick(sites, x, z)[0] / Per | 0; if (got !== isle) { const key = names[isle] + "이 " + names[got] + " 빛깔로"; lost[key] = (lost[key] || 0) + 4; wrong += 4; } }
  console.log(`  땅 ${dots.length * 4}㎡ 가운데 옆 섬 빛깔로 잡히는 곳 ${wrong}㎡`, lost);
  return wrong;
}

const found = solve(), lines = found.map(c => `new Vector3(${c.map(v => v + "f").join(", ")})`);
console.log("구한 값:\n  " + lines.join(",\n  ")); check(found);
let code = fs.readFileSync(Mood, "utf8"); const spot = /(Centers =\s*\{\s*)([\s\S]*?)(\s*\};)/;
if (process.argv[2] === "write") { code = code.replace(spot, (_, a, b, c) => a + lines.join(", ").replace(/((?:new Vector3\([^)]*\), ){3})/g, "$1\n            ").replace(/ \n/g, "\n") + c); fs.writeFileSync(Mood, code); }
const now = [...code.match(spot)[2].matchAll(/new Vector3\((-?[\d.]+)f, (-?[\d.]+)f, (-?[\d.]+)f\)/g)].map(m => [+m[1], +m[2], +m[3]]);
console.log("OrbMood.cs에 적힌 값:"); const bad = now.length !== names.length * Per || check(now) > Enough; console.log(bad ? "다시 옮겨 적어야 한다" : "문제없음"); process.exitCode = bad ? 1 : 0;
