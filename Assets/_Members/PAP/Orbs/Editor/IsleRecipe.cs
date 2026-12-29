using System;
using PAP.EditorTools;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 큰 섬 하나를 짓는 방법. 이 클래스를 물려받은 파일을 새로 넣기만 하면 OrbWorldBuilder가 찾아서 씬에 짓는다.
    /// 섬은 원점에 짓고, 다 지은 뒤 Straits가 정한 자리로 옮긴다. Place는 옛 자리라 쓰지 않는다.
    /// </summary>
    public abstract class IsleRecipe
    {
        /// <summary>던지는 곳에서 건너편 섬을 가리킬 때 쓰는 이름</summary>
        public abstract string Name { get; }
        /// <summary>섬 차례. 1 평야, 2 사막, 3 강, 4 얼음, 5 화산</summary>
        public abstract int Order { get; }
        public abstract Vector3 Place { get; }
        /// <summary>이 섬에서 처음 얻는 구슬과 유리 빛깔</summary>
        public abstract OrbTheme Orb { get; }
        public abstract Color Glass { get; }
        /// <summary>물이 마르면 내려갈 수 있는 곳. 없으면 null</summary>
        public virtual Func<Vector2, bool> Dry => null;

        public abstract IslandPlan Plan();
        /// <summary>조형물과 풍경</summary>
        public abstract void Build(IslandSite site);
        /// <summary>퍼즐과 장치</summary>
        public abstract IsleParts Connect(IslandSite site);
        /// <summary>그 구슬을 이 섬에 꽂았을 때만 조각 위에 서는 것들. 꾸미지 않으면 구슬마다 정해진 풍경만 선다</summary>
        public virtual void Dress(OrbWorlds world, OrbTheme theme) { }
    }
}
