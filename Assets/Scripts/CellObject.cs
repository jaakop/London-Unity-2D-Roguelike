using UnityEngine;

public class CellObject : MonoBehaviour, ICellObject
{
    protected Vector2Int m_Cell;

    public event System.Action OnDestroyed;

    public virtual void Init(Vector2Int cell)
    {
        m_Cell = cell;
    }

    public virtual void PlayerEntered()
    {

    }
    public virtual bool PlayerWantsToEnter()
    {
        return true;
    }

    protected virtual void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
