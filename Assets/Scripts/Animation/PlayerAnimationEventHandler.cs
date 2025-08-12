using System;
using UnityEngine;

namespace Animation
{
    public class PlayerAnimationEventHandler: MonoBehaviour
    {
        public event Action BasicAttackHitEvent;
        public event Action DoubleAttackFirstHitEvent;
        public event Action DoubleAttackSecondHitEvent;
        public event Action HitAnimationCompletedEvent;
        
        public void RegularAttackHitHandler() => BasicAttackHitEvent?.Invoke();
        public void DoubleAttackFirstHitHandler() => DoubleAttackFirstHitEvent?.Invoke();
        public void DoubleAttackSecondHitHandler() => DoubleAttackSecondHitEvent?.Invoke();
        public void HitAnimationCompletedHandler() => HitAnimationCompletedEvent?.Invoke();
    }
}