using UnityEngine;

public interface ICharacterMover
{
    void MoveImmediate(Vector2Int cell);

    void MoveSmooth(Vector2Int cell);
}