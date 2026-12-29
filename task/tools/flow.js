// 처음부터 엔딩까지 막히는 상태가 없는지 본다. 저장소 맨 위에서: node task/tools/flow.js [x]  (x를 붙이면 가장 짧은 길을 적는다)
// 층, 비탈, 판은 Layouts.cs에서, 던지는 방향은 Straits.cs에서 읽는다.
// 1) 지름길을 하나도 쓰지 않는다고 보고 모든 상태를 훑는다. 2) 지름길까지 섞어 아무렇게나 놀아 본 상태에서도 엔딩에 닿는지 본다.
const fs = require("fs"), E = "Assets/_Members/PAP/Orbs/Editor/", N = ["Plain", "Desert", "River", "Ice", "Volcano"], K = ["평야", "사막", "강", "얼음", "화산"];
const lay = fs.readFileSync(E + "Layouts.cs", "utf8"), way = fs.readFileSync(E + "Straits.cs", "utf8");
const boards = [], isles = N.map((n, i) => {
  const part = lay.slice(lay.indexOf(`["${n}"]`)).split("Trails =")[0], isle = { steps: [], own: [] };
  for (const m of part.matchAll(/new Step\("(\w+)", "(\w)", "(\w)"/g)) isle.steps.push([m[1], m[2], m[3]]);
  for (const m of part.matchAll(/new Board\("(\w+)", BoardKind\.\w+, OrbTheme\.(\w+), "(\w)"/g)) { isle.own.push(boards.length); boards.push({ i, name: m[1], orb: N.indexOf(m[2]), level: m[3], bit: 1n << BigInt(boards.length) }); }
  const to = name => isle.steps.find(s => s[0] === name)[2];
  isle.treasure = to("t2"); isle.heart = boards.find(b => b.i === i && b.name === "h2"); isle.bits = isle.own.reduce((a, k) => a | boards[k].bit, 0n);
  return isle;
});
const throws = [...way.matchAll(/From = "(\w+)".*?To = "(\w+)".*?\}/g)].map(m => ({ from: N.indexOf(m[1]), to: N.indexOf(m[2]), level: /Level = "(\w)"/.exec(m[0])?.[1] || "C" }));
// 섬에서 열린 문으로 닿는 층
const memo = new Map();
const levels = (i, open) => { const key = i + ":" + (open & isles[i].bits); let got = memo.get(key); if (got) return got; got = new Set(["F"]); for (let more = true; more;) { more = false; for (const [name, a, b] of isles[i].steps) { const board = boards.find(q => q.i === i && q.name === name); if (board && !(open & board.bit)) continue; if (got.has(a) !== got.has(b)) { got.add(a); got.add(b); more = true; } } } memo.set(key, got); return got; };
const moves = ([open, seats], shortcuts) => {
  const out = [];
  for (const b of boards) { if (open & b.bit || seats[b.orb] !== b.i || (!shortcuts && b.name[0] === "s") || !levels(b.i, open).has(b.level)) continue; out.push([[open | b.bit, seats], `${K[b.i]} 섬에 ${K[b.orb]} 구슬: ${b.name}`]); }
  for (let i = 1; i < 5; i++) if (seats[i] < 0 && levels(i, open).has(isles[i].treasure)) { const s = seats.slice(); s[i] = i; out.push([[open, s], `${K[i]} 구슬 얻음`]); }
  for (const t of throws) if (levels(t.from, open).has(t.level)) seats.forEach((at, orb) => { if (at !== t.from) return; const s = seats.slice(); s[orb] = t.to; out.push([[open, s], `${K[orb]} 구슬 ${K[t.from]} → ${K[t.to]}`]); });
  return out;
};
const key = s => s[0].toString(36) + "|" + s[1].join(), isEnd = ([open, seats]) => isles.every((q, i) => open & q.heart.bit && seats[q.heart.orb] === i);
const Most = 1500000;
const explore = (start, shortcuts, most) => { const at = [start], from = [-1], how = [""], seen = new Map([[key(start), 0]]), back = [[]], ends = []; for (let h = 0; h < at.length && at.length < most; h++) { if (isEnd(at[h])) ends.push(h); for (const [next, text] of moves(at[h], shortcuts)) { const k = key(next); let n = seen.get(k); if (n === undefined) { n = at.length; seen.set(k, n); at.push(next); from.push(h); how.push(text); back.push([]); } back[n].push(h); } } return { at, from, how, back, ends }; };
const start = [0n, [0, -1, -1, -1, -1]], all = explore(start, false, Most), good = new Uint8Array(all.at.length), walk = [...all.ends]; walk.forEach(k => good[k] = 1); while (walk.length) for (const p of all.back[walk.pop()]) if (!good[p]) { good[p] = 1; walk.push(p); }
const dead = good.length - good.reduce((a, b) => a + b, 0); console.log(`지름길 없이: 상태 ${all.at.length}${all.at.length >= Most ? " (너무 많아 멈춤)" : ""}, 엔딩까지 못 가는 상태 ${dead}`);
const path = []; for (let k = all.ends[0]; k > 0; k = all.from[k]) path.unshift(all.how[k]); if (process.argv[2]) console.log(path.join("\n")); console.log(`가장 짧은 길 ${path.length}수, 던지기 ${path.filter(p => p.includes("→")).length}번`);
// 풀 수 있는 것은 모두 풀고 구슬만 옮겨 엔딩을 찾는다. 푸는 것은 아무것도 막지 않으므로 여기서 닿으면 원래 상태에서도 닿는다
// 문이 모두 열리면 구슬은 고리를 따라 어디로든 가므로, 새로 풀리는 판이 끝까지 이어지는지만 본다
const settle = s => { for (;;) { const m = moves(s, true).find(q => !q[1].includes("→")); if (!m) return s; s = m[0]; } }, sure = new Map(), full = (1n << BigInt(boards.length)) - 1n;
const reaches = s => {
  s = settle(s); const line = [];
  while (s[0] !== full) {
    const k = key(s); if (sure.has(k)) break; line.push(k);
    const seen = new Set([k]), q = [s]; let next = null;
    for (let h = 0; h < q.length && !next; h++) for (const [n] of moves(q[h], true)) { const t = settle(n); if (t[0] !== s[0] || t[1].filter(x => x >= 0).length > s[1].filter(x => x >= 0).length) { next = t; break; } const k2 = key(t); if (!seen.has(k2)) { seen.add(k2); q.push(t); } }
    if (!next) return false; s = next;
  }
  for (const k of line) sure.set(k, 1); return true;
};
let seed = 5, tried = 0, stuck = 0; const rnd = n => { seed = (seed + 0x6D2B79F5) | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return Math.floor(((t ^ t >>> 14) >>> 0) / 4294967296 * n); }, until = Date.now() + 15000, sampled = new Set();
while (Date.now() < until) { let s = start; for (let n = 10 + rnd(140); n--;) { let m = moves(s, true); if (!m.length) break; if (rnd(3)) { const t = m.filter(q => q[1].includes("→")); if (t.length) m = t; } s = m[rnd(m.length)][0]; const k = key(s); if (sampled.has(k)) continue; sampled.add(k); tried++; if (!reaches(s)) { stuck++; if (stuck < 4) console.log("막힘", s[1].map((a, o) => K[o] + "@" + (K[a] || "없음")).join(" "), boards.filter(b => s[0] & b.bit).map(b => N[b.i] + "." + b.name).join(" ")); } } }
console.log(`지름길까지 섞어 놀아 본 상태 ${tried}, 엔딩까지 못 가는 상태 ${stuck}`);
process.exit(dead || stuck || !all.ends.length ? 1 : 0);
