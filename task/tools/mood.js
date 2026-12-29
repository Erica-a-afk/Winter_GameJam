// 구슬 빛깔이 해협에서 끊기도록 OrbMood.cs의 Centers 값을 구하고 확인한다. 저장소 맨 위에서: node task/tools/mood.js
// Straits.cs의 섬 자리나 해협을 바꾸면 다시 돌려서 나온 값을 OrbMood.cs에 옮겨 적는다.
//
// 셰이더는 |p - 기준점|² - 무게가 가장 작은 섬의 빛깔을 쓴다. 섬이 고리로 이어져 있어 무게만으로는
// 네 해협에서 경계가 7m쯤 어긋난다. 그래서 기준점도 섬 한가운데에서 조금 옮겨, 경계가 해협을 따라 지나게 한다.
const fs = require("fs"), Dir = "Assets/_Members/PAP/Orbs/";
const HalfGap = 1.7, TipRadius = 6.6, NeckRadius = 6; // Straits.cs와 같다
const Along = 14;  // 해협 한가운데에서 이만큼 떨어진 양옆에서도 경계가 물 위를 지나야 한다
const Enough = 10; // 땅은 원으로 어림한 것이라 해안의 몇 ㎡는 봐준다
const Keep = 0.06; // 기준점을 섬 한가운데에 붙들어 두는 세기

const names = ["Plain", "Desert", "River", "Ice", "Volcano"], text = fs.readFileSync(Dir + "Editor/Straits.cs", "utf8"), place = {};
for (const m of text.matchAll(/\["(\w+)"\] = V\((-?[\d.]+)f, (-?[\d.]+)f\)/g)) place[m[1]] = [+m[2], +m[3]];
const straits = [...text.matchAll(/From = "(\w+)", Launch = V\((-?[\d.]+)f, (-?[\d.]+)f\), To = "(\w+)", Nest = V\((-?[\d.]+)f, (-?[\d.]+)f\)/g)].map(m => {
  const a = place[m[1]], b = place[m[4]], from = [a[0] + +m[2], a[1] + +m[3]], to = [b[0] + +m[5], b[1] + +m[6]], long = Math.hypot(to[0] - from[0], to[1] - from[1]);
  return { a: names.indexOf(m[1]), b: names.indexOf(m[4]), from, to, middle: [(from[0] + to[0]) / 2, (from[1] + to[1]) / 2], way: [(to[0] - from[0]) / long, (to[1] - from[1]) / long] };
});
if (names.some(n => !place[n]) || !straits.length) throw "Straits.cs의 모양이 바뀌어 읽지 못했다";

// 두 섬의 값의 차는 p에 대한 일차식이라 최소제곱으로 풀린다. 섬마다 미지수 셋: 기준점의 이동 x, z와 상수
const size = names.length * 3, A = Array.from({ length: size }, () => Array(size).fill(0)), B = Array(size).fill(0);
function rule(terms, want, weight) {
  for (const [i, x] of terms) { B[i] += weight * x * want; for (const [j, y] of terms) A[i][j] += weight * x * y; }
}
const span = 100; // 미지수의 크기를 비슷하게 맞춘다
for (const s of straits) for (const side of [-1, 0, 1]) {
  const p = [s.middle[0] - s.way[1] * side * Along, s.middle[1] + s.way[0] * side * Along], a = place[names[s.a]], b = place[names[s.b]], gap = Math.hypot(a[0] - b[0], a[1] - b[1]) * 2;
  const row = (i, o, sign) => [[i * 3, -2 * (p[0] - o[0]) * sign / gap], [i * 3 + 1, -2 * (p[1] - o[1]) * sign / gap], [i * 3 + 2, span * sign / gap]];
  const d = o => (p[0] - o[0]) ** 2 + (p[1] - o[1]) ** 2;
  rule([...row(s.a, a, 1), ...row(s.b, b, -1)], (d(b) - d(a)) / gap, side ? 0.15 : 3);
}
for (let i = 0; i < names.length; i++) { rule([[i * 3, 1]], 0, Keep * Keep); rule([[i * 3 + 1, 1]], 0, Keep * Keep); }
rule([[2, 1]], 0, 1); // 평야 섬을 기준으로 삼는다
for (let c = 0; c < size; c++) {
  let best = c; for (let r = c; r < size; r++) if (Math.abs(A[r][c]) > Math.abs(A[best][c])) best = r;
  [A[c], A[best]] = [A[best], A[c]]; [B[c], B[best]] = [B[best], B[c]];
  for (let r = 0; r < size; r++) if (r !== c) { const k = A[r][c] / A[c][c]; for (let j = c; j < size; j++) A[r][j] -= k * A[c][j]; B[r] -= k * B[c]; }
}
const X = B.map((b, i) => b / A[i][i]);
// 기준점(섬 기준)과 무게. |p-o-m|² - w = |p-o|² - 2m·(p-o) + 상수
const solved = names.map((_, i) => { const m = [X[i * 3], X[i * 3 + 1]]; return [m[0], m[1], m[0] ** 2 + m[1] ** 2 - X[i * 3 + 2] * span].map(v => Math.round(v * 10) / 10); });

function check(centers) {
  const value = (p, i) => (p[0] - place[names[i]][0] - centers[i][0]) ** 2 + (p[1] - place[names[i]][1] - centers[i][1]) ** 2 - centers[i][2];
  const pick = p => names.reduce((best, _, i) => value(p, i) < value(p, best) ? i : best, 0);
  let wrong = 0;
  for (const s of straits) {
    // 한가운데에서 양쪽으로 걸어가며 경계를 찾는다
    const at = t => pick([s.middle[0] + s.way[0] * t, s.middle[1] + s.way[1] * t]); let t = -30; while (t < 30 && at(t) === s.a) t += 0.05;
    console.log(`  ${names[s.a]} -> ${names[s.b]}: 경계가 해협 한가운데에서 ${t.toFixed(1)}m`);
  }
  names.forEach((name, i) => {
    const source = fs.readFileSync(Dir + "Editor/" + name + "Isle.cs", "utf8"), start = source.indexOf("Land = new[]");
    const land = [...source.slice(start, source.indexOf("BeachIn", start)).matchAll(/new Vector3\((-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f\)/g)].map(m => [+m[1], +m[2], +m[3]]);
    for (const s of straits) {
      if (s.a !== i && s.b !== i) continue;
      const root = s.a === i ? s.from : s.to, sign = s.a === i ? 1 : -1, tip = [0, 1].map(k => s.middle[k] - s.way[k] * sign * (HalfGap + TipRadius));
      for (let k = 0; k <= 10; k++) land.push([0, 1].map(j => root[j] + (tip[j] - root[j]) * k / 10 - place[name][j]).concat(k === 10 ? TipRadius : NeckRadius));
    }
    const lost = {}; let count = 0;
    for (let x = -130; x <= 130; x += 0.5) for (let z = -110; z <= 110; z += 0.5) if (land.some(c => (x - c[0]) ** 2 + (z - c[1]) ** 2 < c[2] ** 2)) {
      count++; const got = pick([x + place[name][0], z + place[name][1]]); if (got !== i) { lost[names[got]] = (lost[names[got]] || 0) + 0.25; wrong += 0.25; }
    }
    console.log(`  ${name}: 땅 ${(count * 0.25).toFixed(0)}㎡, 옆 섬 빛깔로 잡히는 곳 ${Object.entries(lost).map(([k, v]) => k + " " + v.toFixed(0) + "㎡").join(", ") || "없음"}`);
  });
  return wrong;
}

console.log("구한 값 (x, z, 무게):"); solved.forEach((c, i) => console.log(`  ${names[i]}: new Vector3(${c.map(v => v + "f").join(", ")})`));
check(solved);
const used = fs.readFileSync(Dir + "Scripts/OrbMood.cs", "utf8").match(/Centers =\s*\{([\s\S]*?)\};/);
if (used) {
  const now = [...used[1].matchAll(/new Vector3\((-?[\d.]+)f, (-?[\d.]+)f, (-?[\d.]+)f\)/g)].map(m => [+m[1], +m[2], +m[3]]);
  console.log("OrbMood.cs에 적힌 값:"); const wrong = check(now); const bad = now.length !== names.length || wrong > Enough; console.log(bad ? "다시 옮겨 적어야 한다" : "문제없음"); process.exitCode = bad ? 1 : 0;
}
