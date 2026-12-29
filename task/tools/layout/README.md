# 섬 설계 도구

섬 다섯의 층, 비탈, 판 마흔다섯, 길을 계산한다. 결과는 `Assets/_Members/PAP/Orbs/Editor/Layouts.cs`와 `Sockets.cs`에 적힌다. 두 파일은 손으로 고치지 않는다.

1. `lay.js` 에서 층(`lv`), 비탈(`ramp`), 판 자리(`bd`), 받침·심장·구슬 자리를 고친다. 물길과 못은 `water.js`.
2. `node draw.js Plain` 은 길이 이어지는지, 문을 닫으면 막히는지, 판이 층과 바다에 걸치지 않는지 살피고 `Plain.ppm` 그림을 남긴다.
3. `node gen.js Plain` 은 그 섬의 판 아홉을 새로 만들고 푼다. `p_Plain.json` 에 남는다. 뒤에 판 이름을 붙이면(`node gen.js Plain h2`) 그 판만 새로 만든다. 지은 씬에서 설 수 없던 칸은 `stuck.json` 에 적어 두면 비켜서 만든다. 40초쯤 걸린다.
4. `node emit.js` 는 다섯 섬을 모두 C# 파일에 적는다.
