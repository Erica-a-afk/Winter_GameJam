using System;
using UnityEngine;

namespace PAP
{
    /// <summary>용암을 부으면 켜지는 봉화. 켜진 봉화에 빈 항아리를 던지면 용암을 다시 떠 온다.</summary>
    public class Beacon : MonoBehaviour, IPourTarget, IFireSource
    {
        [SerializeField] private GameObject flame;
        [SerializeField] private ParticleSystem burst;

        public event Action Lit;

        public bool IsLit { get; private set; }

        public bool Accepts(JarContent content) => !IsLit && content == JarContent.Lava;

        public void Pour(JarContent content)
        {
            IsLit = true;
            flame.SetActive(true);
            burst.Play();
            Lit?.Invoke();
        }
    }
}
