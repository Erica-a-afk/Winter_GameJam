// 다섯 섬을 처음부터 끝까지 돌 수 있는지 본다. 저장소 맨 위에서: node task/tools/flow.js [now]
//   그냥 돌리면 기획대로(강 섬 계단이 이어지고, 옮기기로 한 퍼즐이 옮겨진 뒤)를 보고, now를 붙이면 2026-12-29에 잰 씬 그대로를 본다.
//
// 상태 = 섬마다 푼 퍼즐 + 구슬마다 놓인 자리. 할 수 있는 행동을 모두 훑어, 엔딩까지 갈 길이 끊긴 상태가 있는지 센다.
// 거북이는 구슬 없이 언제든 헤엄쳐 어느 섬의 해변으로든 갈 수 있고, 푼 결과는 되돌아가지 않는다.
const Now = process.argv[2] === "now";
const Isles = ["평야", "사막", "강", "얼음", "화산"], Orbs = ["평야", "사막", "강", "얼음", "화산"];
const [P, D, R, I, V] = [0, 1, 2, 3, 4];

// 섬 안의 구역. need(그 섬에서 푼 퍼즐을 보는 함수, 꽂힌 구슬)가 참이면 해변에서 걸어갈 수 있다.
// 문을 여닫는 모든 조합으로 씬에서 잰 표를 식으로 옮긴 것이다. "바닥"은 받침이 있는, 언제나 갈 수 있는 곳이다
const Regions = [
  { isle: P, name: "바닥", need: () => true },
  { isle: P, name: "서쪽 곶", need: s => s(P) || (!Now && s(R)) },
  { isle: P, name: "동쪽 마을", need: s => s(D) || (s(I) && s(V)) },
  { isle: D, name: "바닥", need: () => true },
  { isle: D, name: "메사", need: (s, orb) => orb === P },
  { isle: D, name: "무덤", need: (s, orb) => orb === P && s(P) },
  { isle: D, name: "동쪽 곶", need: s => s(D) || s(V) },
  { isle: R, name: "바닥", need: () => true },
  { isle: R, name: "동문 밖", need: s => s(R) || (Stair(s) && s(I) && s(P)) },
  { isle: R, name: "절벽 위", need: s => Stair(s) || (s(R) && s(P) && s(I)) },
  { isle: R, name: "동쪽 곶", need: s => (s(R) && s(P)) || (Stair(s) && s(I)) },
  { isle: I, name: "바닥", need: () => true },
  { isle: I, name: "빙벽 위", need: s => s(R) },
  { isle: I, name: "북서 곶", need: s => s(D) && (s(I) || s(V)) },
  { isle: V, name: "바닥", need: () => true },
  { isle: V, name: "대장간 안", need: s => s(I) },
  { isle: V, name: "서남 곶", need: s => s(P) || (s(R) && s(V)) }
];
function Stair(s) { return !Now && s(D); } // 지금 씬은 계단 앞이 바닷물이라 문을 열어도 못 오른다
const at = (isle, name) => { const i = Regions.findIndex(r => r.isle === isle && r.name === name); if (i < 0) throw name; return i; };

// 구슬이 처음 있는 자리
const Start = [at(P, "바닥"), at(D, "무덤"), at(R, "절벽 위"), at(I, "빙벽 위"), at(V, "대장간 안")];
// 퍼즐이 바닥이 아닌 곳에 있으면 그 구역에 갈 수 있어야 푼다
const PuzzleAt = (isle, orb) => Now ? null : isle === P && orb === I ? at(P, "동쪽 마을") : isle === R && orb === P ? at(R, "동문 밖") : null;
// 해협 너머로 던지기. 벼랑 둘(사막 -> 평야, 화산 -> 평야)은 한쪽으로만 던진다
const Throws = [
  [at(P, "서쪽 곶"), at(D, "바닥")], [at(D, "바닥"), at(P, "서쪽 곶")], [at(D, "동쪽 곶"), at(P, "서쪽 곶")],
  [at(P, "동쪽 마을"), at(R, "바닥")], [at(R, "바닥"), at(P, "동쪽 마을")],
  [at(R, "동쪽 곶"), at(I, "바닥")], [at(I, "바닥"), at(R, "동쪽 곶")],
  [at(I, "북서 곶"), at(V, "바닥")], [at(V, "바닥"), at(I, "북서 곶")], [at(V, "서남 곶"), at(P, "동쪽 마을")]
];
// 섬마다 심장을 깨우는 구슬
const Hearts = [I, R, V, P, D];

// 심장만 깨우거나 아무 데도 새로 이어 주지 않는 퍼즐은 상태에서 뺀다. 심장은 다섯 구슬이 제자리에 모인 뒤에 풀어도 된다
const Useful = [[P, P], [P, D], [P, I], [P, V], [D, P], [D, D], [D, V], [R, P], [R, D], [R, R], [R, I], [I, D], [I, R], [I, I], [I, V], [V, P], [V, R], [V, I], [V, V]].concat(Now ? [] : [[P, R]]);
const bit = Array.from({ length: 5 }, () => Array(5).fill(-1)); Useful.forEach(([isle, orb], i) => bit[isle][orb] = i);
const solved = (done, isle, orb) => bit[isle][orb] >= 0 && (done >> bit[isle][orb] & 1) === 1;
const memo = new Map();
// seat: 그 구역이 있는 섬에 꽂힌 구슬(-1이면 없음)
function open(done, region, seat) {
  const key = (done * 32 + region) * 8 + seat + 1; let got = memo.get(key);
  if (got === undefined) { const r = Regions[region]; memo.set(key, got = !!r.need(orb => solved(done, r.isle, orb), seat)); }
  return got;
}
const floor = Isles.map((_, i) => at(i, "바닥"));
// 구슬을 꽂지 않아도 갈 수 있는 구역에 놓인 구슬은 바닥에 있는 것과 같다
const settle = (done, region) => open(done, region, -1) ? floor[Regions[region].isle] : region;
// 이미 열린 길 때문에 풀어도 더는 아무것도 바꾸지 않는 퍼즐은 푼 것으로 친다. 갈 수 있는 곳이 똑같은 상태를 한 번만 보기 위해서다
const same = new Map();
function trim(done) {
  let got = same.get(done); if (got !== undefined) return got;
  got = done;
  for (let isle = 0; isle < 5; isle++) for (const b of bit[isle]) {
    if (b < 0 || got >> b & 1) continue;
    const rest = bit[isle].filter(x => x >= 0 && x !== b && !(got >> x & 1)); let matters = false;
    for (let m = 0; m < 1 << rest.length && !matters; m++) { const base = rest.reduce((d, x, i) => m >> i & 1 ? d | 1 << x : d, got); matters = Regions.some((g, i) => g.isle === isle && [-1, 0, 1, 2, 3, 4].some(o => open(base, i, o) !== open(base | 1 << b, i, o))); }
    if (!matters) got |= 1 << b;
  }
  same.set(done, got); return got;
}
const Size = 32, Room = Size ** 5;
const pack = (done, spots) => spots.reduce((k, s) => k * Size + s, 0) + done * Room;
function unpack(key) { const done = Math.floor(key / Room); let rest = key % Room; const spots = Array(5); for (let i = 4; i >= 0; i--) { spots[i] = rest % Size; rest = Math.floor(rest / Size); } return [done, spots]; }

function* moves(key) {
  const [done, spots] = unpack(key), next = (more, orb, spot) => { const now = trim(done | more), to = spots.slice(); if (orb >= 0) to[orb] = spot; return pack(now, to.map(s => settle(now, s))); };
  for (let isle = 0; isle < 5; isle++) {
    const base = floor[isle];
    for (let seat = -1; seat < 5; seat++) {
      if (seat >= 0 && spots[seat] !== base) continue;
      if (seat >= 0 && bit[isle][seat] >= 0 && !solved(done, isle, seat)) { const where = PuzzleAt(isle, seat); if (where === null || open(done, where, seat)) yield [next(1 << bit[isle][seat], -1), 0, `${Isles[isle]} 섬에서 ${Orbs[seat]} 구슬 퍼즐을 푼다`, -1]; }
      for (let orb = 0; orb < 5; orb++) {
        const from = spots[orb]; if (orb === seat || Regions[from].isle !== isle || !open(done, from, seat)) continue;
        if (from !== base) yield [next(0, orb, base), 0, `${Isles[isle]} 섬 ${Regions[from].name}에서 ${Orbs[orb]} 구슬을 가져온다`, orb];
        if (seat >= 0) for (let to = 0; to < Regions.length; to++) if (to !== from && Regions[to].isle === isle && !open(done, to, -1) && open(done, to, seat)) yield [next(0, orb, to), 0, `${Orbs[orb]} 구슬을 ${Regions[to].name}에 둔다`, orb];
        for (const [a, b] of Throws) if (Regions[a].isle === isle && open(done, a, seat)) yield [next(0, orb, b), 1, `${Orbs[orb]} 구슬을 ${Isles[isle]} -> ${Isles[Regions[b].isle]} 섬으로 던진다`, orb];
      }
    }
  }
}

// 섬에서 섬으로 가는 데 필요한 던지기 횟수. 못 가면 Infinity
const ways = new Map();
function throwsFrom(done) {
  let got = ways.get(done); if (got) return got;
  got = Isles.map((_, i) => Isles.map((_, j) => i === j ? 0 : Infinity));
  for (const [a, b] of Throws) if (open(done, a, -1) && open(done, b, -1)) got[Regions[a].isle][Regions[b].isle] = 1;
  for (let k = 0; k < 5; k++) for (let i = 0; i < 5; i++) for (let j = 0; j < 5; j++) got[i][j] = Math.min(got[i][j], got[i][k] + got[k][j]);
  ways.set(done, got); return got;
}
const heartsReady = done => Hearts.every((orb, isle) => { const where = PuzzleAt(isle, orb); return where === null || open(done, where, -1); });
// 모든 구슬이 바닥에 있고 섬이 모두 양쪽으로 이어졌으면, 그 뒤로는 무엇을 해도 엔딩에 갈 수 있다. 길은 늘기만 하기 때문이다
const isFree = (done, spots) => spots.every(s => floor.includes(s)) && heartsReady(done) && throwsFrom(done).every(row => row.every(x => x < Infinity)) && Throws.every(([a, b]) => !open(done, a, -1) || open(done, b, -1));
const isEnd = (done, spots) => heartsReady(done) && Hearts.every((orb, isle) => spots[orb] === floor[isle]);

// ---- 막히는 상태 찾기
const first = pack(0, Start.map(s => settle(0, s))), id = new Map([[first, 0]]), list = [first], back = [[]], good = [];
for (let n = 0; n < list.length; n++) {
  const [done, spots] = unpack(list[n]);
  if (isEnd(done, spots) || isFree(done, spots)) { good.push(n); continue; }
  for (const [to] of moves(list[n])) { let m = id.get(to); if (m === undefined) { m = list.length; id.set(to, m); list.push(to); back.push([]); } if (m !== n) back[m].push(n); }
}
const isGood = new Uint8Array(list.length); good.forEach(n => isGood[n] = 1);
for (let i = 0; i < good.length; i++) for (const n of back[good[i]]) if (!isGood[n]) { isGood[n] = 1; good.push(n); }
const bad = list.map((_, n) => n).filter(n => !isGood[n]);
const tell = key => { const [done, spots] = unpack(key); return `푼 것(풀 까닭이 없어진 것도 넣음): ${Useful.filter(([i, o]) => solved(done, i, o)).map(([i, o]) => Isles[i] + "섬-" + Orbs[o]).join(", ") || "없음"} / 구슬: ${spots.map((s, o) => `${Orbs[o]}=${Isles[Regions[s].isle]}섬 ${Regions[s].name}`).join(", ")}`; };
console.log(Now ? "[지금 씬 그대로]" : "[기획대로]");
console.log(`훑은 상태 ${list.length}개, 막히는 상태 ${bad.length}개`);
const most = Math.max(...bad.map(n => unpack(list[n])[0].toString(2).replace(/0/g, "").length), -1);
bad.filter(n => unpack(list[n])[0].toString(2).replace(/0/g, "").length === most).slice(0, 3).forEach(n => console.log("  막힘 예: " + tell(list[n])));

// ---- 가장 적게 던지는 순서
const far = throwsFrom((1 << Useful.length) - 1), least = spots => spots.reduce((sum, s, orb) => sum + far[Regions[s].isle][Hearts.indexOf(orb)], 0);
const cost = new Map([[first, 0]]), came = new Map(), steps = []; const put = (f, key) => (steps[f] ??= []).push(key); put(least(unpack(first)[1]), first);
let end = null, looked = 0;
for (let f = 0; f < steps.length && end === null && looked < 6e6; f++) for (let i = 0; steps[f] && i < steps[f].length; i++) {
  const key = steps[f][i], [done, spots] = unpack(key), g = cost.get(key); if (g + least(spots) !== f) continue;
  looked++; if (isEnd(done, spots)) { end = key; break; }
  for (const [to, price, text, orb] of moves(key)) { const now = g + price; if (now < (cost.get(to) ?? Infinity)) { cost.set(to, now); came.set(to, [key, text, price ? orb : -1]); put(now + least(unpack(to)[1]), to); } }
}
if (end === null) console.log("엔딩까지 가는 순서가 없다");
else {
  const path = []; for (let key = end; key !== first; key = came.get(key)[0]) path.unshift(came.get(key));
  const total = Array(5).fill(0); path.forEach(([, , orb]) => { if (orb >= 0) total[orb]++; });
  console.log(`가장 적게 던지면 ${cost.get(end)}번. 구슬마다: ${total.map((n, o) => Orbs[o] + " " + n).join(", ")}`);
  path.forEach(([, text], i) => console.log(`  ${i + 1}. ${text}`)); console.log(`  ${path.length + 1}. 구슬을 제자리에 꽂고 남은 심장을 깨운다: ${Hearts.map((o, i) => Isles[i] + "섬=" + Orbs[o]).join(", ")}`);
}
process.exitCode = bad.length || end === null ? 1 : 0;
