using System;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>밟으면 퍼즐이 처음으로 돌아가는 발판.</summary>
    public class ResetPlate : MonoBehaviour
    {
        private const float PressDepth = 0.14f;
        private const float PressTime = 0.18f;

        [SerializeField] private BoxCollider sensor;
        [SerializeField] private Transform plate;
        [SerializeField] private ResetBell bell;

        private bool isPressed;

        public event Action Pressed;

        private void FixedUpdate()
        {
            bool pressed = PressurePlate.HasTurtle(sensor);
            if (pressed == isPressed) return;
            isPressed = pressed;
            plate.DOKill();
            plate.DOLocalMoveY(pressed ? -PressDepth : 0f, PressTime).SetLink(gameObject);
            if (!pressed) return;
            SoundPlayer.Play(Sound.PlateDown, transform.position);
            bell.Ring();
            Pressed?.Invoke();
        }
    }
}
