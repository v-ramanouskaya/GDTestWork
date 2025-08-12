using UnityEngine;

namespace PlayerBehaviour.Configs
{
    [CreateAssetMenu(fileName = "PlayerAttackConfig", menuName = "Configs/PlayerAttackConfig")]

    public class AttackConfig : ScriptableObject
    {
        [Header("Basic Attack")]
        public float attackRange = 2f;
        public float attackCooldown = 0.5f;
        public int attackDamage = 5;
        [Header("Super Attack")]
        public float superAttackRange = 3f;
        public float superAttackCooldown = 5f;
        public int superAttackDamage = 10;
    }
}