using UnityEngine;

public interface ICellObject
{
    void Init(Vector2Int cell);
    void PlayerEntered();
    bool PlayerWantsToEnter();
    
    GameObject gameObject { get; }

    event System.Action OnDestroyed;
}
