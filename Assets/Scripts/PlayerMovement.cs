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
        // Get the current player position
        Vector2Int currentPos = new Vector2Int(1, 1); // Assuming starting position is (1,1)
        Vector2Int newCellTarget = currentPos + direction;

        CellData cellData = m_Board.GetCellData(newCellTarget);
        if (cellData != null && cellData.Passable)
        {
            // Move the player to the new cell
            currentPos = newCellTarget;
        }
    }
}
