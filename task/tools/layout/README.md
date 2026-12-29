# 섬 설계 도구

섬 다섯의 땅, 층, 비탈, 이음매, 판 일흔다섯, 길을 계산한다. 결과는 `Assets/_Members/PAP/Orbs/Editor/`의 `Layouts.cs`, `Sockets.cs`, `Straits.cs`에 적힌다. 세 파일의 숫자는 손으로 고치지 않는다.

1. `lay.js`에서 땅(`land`), 층(`lv`), 비탈과 문(`ramp`), 이음매 셋(`seam`), 받침·심장·구슬·심장 조각(`seat`, `heart`, `treasure`, `shard`)을 고친다. 섬들이 놓이는 자리는 `draw.js`가 원을 따라 정한다.
2. `node draw.js Plain`은 길이 이어지는지, 문을 닫으면 막히는지, 판이 층과 바다에 걸치지 않는지 살피고 `Plain.ppm` 그림을 남긴다.
3. `node gen.js Plain`은 제 구슬의 판 셋(`p_Plain.json`), `node mixgen.js Plain`은 두 장치가 섞인 판 열둘(`m_Plain.json`)을 새로 만들고 푼다. `mixgen.js`는 거북이가 판 안에 갇힐 수 있는 판을 버린다. 섬마다 1분 안쪽이고 다섯을 한꺼번에 돌려도 된다.
4. 어느 판이 무엇을 여는지는 `locks.js`에 있다. 고치면 `node ../flow.js`로 막히지 않는지 본다.
5. `node emit.js`는 다섯 섬을 모두 C# 파일에 적는다. 그다음 `node ring.js`(판 둘레 칸, `Walk.cs`가 읽는다)와 저장소 맨 위에서 `node task/tools/mood.js write`를 돌린다.
6. `node check.js`는 `Layouts.cs`에 적힌 판 일흔다섯을 게임과 같은 규칙으로 다시 푼다.

7. `node walk.js`는 받침, 판, 구슬, 던지는 곶 사이를 실제로 걷는 거리를 잰다. `node drop.js`는 벼랑에서 뛰어내리는 지름길(`drop`)의 자리를 고른다. 땅이나 받침을 옮기면 둘 다 다시 돌린다. 되풀이해서 걷는 길은 60m(10초)를 넘기지 않는다.

복합 판의 규칙은 `mix.js`와 `Orbs/Scripts/MixYard.cs` 두 곳에 있다. 한쪽을 바꾸면 다른 쪽도 바꾼다.
