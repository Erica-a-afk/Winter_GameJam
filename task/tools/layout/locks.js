// 판을 풀면 무엇이 열리는지. 이음매 a 옆에는 g1과 g2, b 옆에는 g3과 새 구슬, c 옆에는 지름길 s가 있다.
// 여기에 없는 판은 그 이음매의 조각 우리를 연다. 우리의 빗장은 둘이라 아무 판이나 둘을 풀면 된다. 조각 셋이 모이면 섬의 심장이 깨어난다.
module.exports={Need:2,
Plain:{aP:'g1',aV:'g2',bP:'g3',cV:'s'},
Desert:{aP:'g1',aD:'g2',bP:'orb',bD:'g3',cP:'s'},
River:{aD:'g1',aR:'g2',bP:'orb',bR:'g3',cD:'s'},
Ice:{aR:'g1',aI:'g2',bD:'orb',bI:'g3',cR:'s'},
Volcano:{aI:'g1',aV:'g2',bR:'orb',bV:'g3',cI:'s'}};
