using Animation;
using PlayerBehaviour.Configs;
using UI;
using UnityEngine;

namespace PlayerBehaviour
{
    public class AttackBehaviour : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private AttackConfig config;
        [SerializeField] private LayerMask enemyLayer;

        private PlayerAnimationEventHandler _animationEventHandler;
        private IInputService _inputService;

        private float _attackCooldownTimeLeft;
        private float _superAttackCooldownTimeLeft;
        private bool _isAttackInProgress = false;

        private static readonly int AttackAnimatorTriggerName = Animator.StringToHash("Attack");
        private static readonly int SuperAttackAnimatorTriggerName = Animator.StringToHash("SuperAttack");
        private CombatUIController _combatUiController;

        public void Initialize(IInputService playerInputService, CombatUIController combatUIController)
        {
            _inputService = playerInputService;
            _combatUiController = combatUIController;

            _combatUiController.AttackButtonClickEvent += TryPerformAttack;
            _combatUiController.SuperAttackButtonClickEvent += TryPerformSuperAttack;
        }

        private void Awake()
        {
            _animationEventHandler = GetComponent<PlayerAnimationEventHandler>();
            config.superAttackCooldown = config.superAttackCooldown;
            
            SubscribeAnimationEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeAnimationEvents();
        }

        private void SubscribeAnimationEvents()
        {
            if (!_animationEventHandler)
            {
                Debug.LogError("Animation handler is missing");
                return;
            }

            _animationEventHandler.BasicAttackHitEvent += BasicAttackHitHandler;
            _animationEventHandler.DoubleAttackFirstHitEvent += DoubleAttackHitHandler;
            _animationEventHandler.HitAnimationCompletedEvent += HitAnimationCompletedHandler;
        }

        private void UnsubscribeAnimationEvents()
        {
            if (!_animationEventHandler)
            {
                Debug.LogError("Animation handler is missing");
                return;
            }

            _animationEventHandler.BasicAttackHitEvent -= BasicAttackHitHandler;
            _animationEventHandler.DoubleAttackFirstHitEvent -= DoubleAttackHitHandler;
        }

        private void Update()
        {
            UpdateCooldowns();
    
            if(_inputService == null)
                return;
            
            if (_inputService.IsAttackKeyPressed)
                TryPerformAttack();

            if (_inputService.IsSuperAttackKeyPressed)
                TryPerformSuperAttack();
        }

        private void UpdateCooldowns()
        {
            _attackCooldownTimeLeft = Mathf.Max(0, _attackCooldownTimeLeft - Time.deltaTime);
            _superAttackCooldownTimeLeft = Mathf.Max(0, _superAttackCooldownTimeLeft - Time.deltaTime);
        }

        private void HitAnimationCompletedHandler() => _isAttackInProgress = false;

        private void TryPerformAttack()
        {
            if(!CanPerformBaseAttack())
                return;

            animator.SetTrigger(AttackAnimatorTriggerName);
            _isAttackInProgress = true;
        }

        private void TryPerformSuperAttack()
        {
            if(!CanPerformDoubleAttack())
                return;

            animator.SetTrigger(SuperAttackAnimatorTriggerName);
            _isAttackInProgress = true;
            _combatUiController.PlayCooldownAnimation(config.superAttackCooldown);

            _superAttackCooldownTimeLeft = config.superAttackCooldown;
        }

        private bool CanPerformBaseAttack()
        {
            return !_isAttackInProgress;
        }

        private bool CanPerformDoubleAttack()
        {
            if (_isAttackInProgress)
                return false;
    
            return _superAttackCooldownTimeLeft <= 0;
        }

        private Enemie GetNearestEnemyInRange(float range)
        {
            var closestDistanceSqr = range * range;
            Enemie nearestEnemy = null;
            var currentPosition = transform.position;

            var hits = new Collider[10]; 
            var enemiesInRangeCount = Physics.OverlapSphereNonAlloc(currentPosition, range, hits, enemyLayer);

            for (var i = 0; i < enemiesInRangeCount; i++)
            {
                if (!hits[i].TryGetComponent<Enemie>(out var enemy)) continue;
                
                if (enemy.IsDead)
                    continue;
                
                var dSqrToTarget = (enemy.transform.position - currentPosition).sqrMagnitude;
        
                if (dSqrToTarget < closestDistanceSqr)
                {
                    closestDistanceSqr = dSqrToTarget;
                    nearestEnemy = enemy;
                }
            }

            return nearestEnemy;
        }

        private void BasicAttackHitHandler()
        {
            var closestEnemy = GetNearestEnemyInRange(config.attackRange);
            if (closestEnemy == null)
                return;

            closestEnemy.TakeDamage(config.attackDamage);
        }

        private void DoubleAttackHitHandler()
        {
            var closestEnemy = GetNearestEnemyInRange(config.attackRange);
            if (closestEnemy == null)
                return;

            closestEnemy.TakeDamage(config.superAttackDamage);
        }
    }
}
