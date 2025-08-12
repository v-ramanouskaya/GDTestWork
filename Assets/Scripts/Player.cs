using InputService;
using PlayerBehaviour;
using UI;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _addHpOnEnemyKill = 5;
    [SerializeField] private CombatUIController _combatUIController;
    
    public float Hp;
    private float lastAttackTime = 0;
    private bool isDead = false;
    public Animator AnimatorController;
    private IInputService _playerInputService;

    private AttackBehaviour _attackBehaviour;
    private MovementBehaviour _movementBehaviour;

    private void Awake()
    {
        _playerInputService = new PCInputService();
        _attackBehaviour = GetComponent<AttackBehaviour>();
        _movementBehaviour = GetComponent<MovementBehaviour>();

        if (_attackBehaviour == null || _movementBehaviour == null)
        {
            Debug.LogError("Missing behaviour components");
            return;            
        }

        //Should be replaced with DI injections
        _attackBehaviour.Initialize(_playerInputService, _combatUIController);
        _movementBehaviour.Initialize(_playerInputService);

        SceneManager.Instance.EnemyKilledEvent += _ => AddHpOnEnemyKill();
    }

    private void AddHpOnEnemyKill()
    {
        ChangeHP(_addHpOnEnemyKill);
    }

    private void ChangeHP(int value) => Hp += value;

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (Hp <= 0)
        {
            Die();
            return;
        }
    }

    private void Die()
    {
        isDead = true;
        AnimatorController.SetTrigger("Die");

        SceneManager.Instance.GameOver();
        _attackBehaviour.enabled = false;
        _movementBehaviour.enabled = false;
    }
}
