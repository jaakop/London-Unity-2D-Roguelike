using UnityEngine;

public class PlayerMovement
{
    private IBoard m_Board;

    private Vector2Int m_CellPosition;
    public Vector2Int CellPosition => m_CellPosition; 
    
    public PlayerMovement(IBoard board, Vector2Int startingPosition)
    {
        m_Board = board;
        m_CellPosition = startingPosition; // Initialize starting position
    }

    public void Move(Vector2Int direction)
    {
        Vector2Int newCellTarget = m_CellPosition + direction;

        CellData cellData = m_Board.GetCellData(newCellTarget);
        if (cellData != null && cellData.Passable)
        {
            if(cellData.ContainedObject != null)
            {
                if(cellData.ContainedObject.PlayerWantsToEnter())
                {
                    m_CellPosition = newCellTarget;
                    cellData.ContainedObject.PlayerEntered();
                }
            }
            else
            {
                m_CellPosition = newCellTarget;
            }
        }
    }
}
