using UnityEngine;

namespace InputService
{
    public class PCInputService: IInputService
    {
        public Vector2 MovementDirection => new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );
        
        public bool IsAttackKeyPressed => Input.GetKeyDown(KeyCode.H);
        public bool IsSuperAttackKeyPressed => Input.GetKeyDown(KeyCode.J);
    }
}