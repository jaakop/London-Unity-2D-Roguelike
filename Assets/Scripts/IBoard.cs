using UnityEngine;

public interface IBoard
{
    CellData GetCellData(Vector2Int cellIndex);
}