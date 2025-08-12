using UnityEngine;

namespace PlayerBehaviour
{
    public class MovementBehaviour : MonoBehaviour
    {
        [Range(3f, 6f)] [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private Animator _animatorController;

        private IInputService _inputService;
        private Rigidbody _rigidbody;
        private Transform _transform;

        private static readonly int SpeedAnimatorParam = Animator.StringToHash("Speed");
    
        public void Initialize(IInputService playerInputService) => _inputService = playerInputService;

        private void Awake()
        {
            _transform = gameObject.GetComponent<Transform>();
        }

        private void Update()
        {        
            if (_inputService == null)
                return;
        
            Move();
        }

        private void Move()
        {
            var inputMovementDirection = _inputService.MovementDirection;

            if (inputMovementDirection == Vector2.zero){
                _animatorController.SetFloat(SpeedAnimatorParam, 0);
                return;
            }

            var direction = new Vector3(_inputService.MovementDirection.x, 0, _inputService.MovementDirection.y).normalized;
            _transform.position += direction * (_moveSpeed * Time.deltaTime);

            if (direction != Vector3.zero)
                _transform.rotation = Quaternion.LookRotation(direction);

            _animatorController.SetFloat(SpeedAnimatorParam, _moveSpeed);
        }
    }
}

