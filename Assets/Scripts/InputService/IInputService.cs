using UnityEngine;

public interface IInputService
{
    Vector2 MovementDirection { get; }
    bool IsAttackKeyPressed { get; }
    bool IsSuperAttackKeyPressed { get; }
}
