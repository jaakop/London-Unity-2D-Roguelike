using UnityEngine;

public class PlayerMovement
{
    private IBoard m_Board;
    private ICharacterMover m_CharacterMover;
	private ITurnManager m_TurnManager;

    private Vector2Int m_CellPosition;
    public Vector2Int CellPosition => m_CellPosition; 
    
    public PlayerMovement(IBoard board, ICharacterMover characterMover, ITurnManager turnManager, Vector2Int startingPosition)
    {
        m_Board = board;
        m_CharacterMover = characterMover;
        m_TurnManager = turnManager;
        m_CellPosition = startingPosition; // Initialize starting position

        m_CharacterMover.MoveImmediate(m_CellPosition);
    }

    public void Move(Vector2Int direction)
    {
        Vector2Int newCellTarget = m_CellPosition + direction;

        CellData cellData = m_Board.GetCellData(newCellTarget);
        if (cellData != null && cellData.Passable)
        {
            m_TurnManager.Tick();
            if(cellData.ContainedObject != null)
            {
                if(cellData.ContainedObject.PlayerWantsToEnter())
                {
                    m_CellPosition = newCellTarget;
                    m_CharacterMover.MoveSmooth(m_CellPosition);
                    cellData.ContainedObject.PlayerEntered();
                }
            }
            else
            {
                m_CellPosition = newCellTarget;
                m_CharacterMover.MoveSmooth(m_CellPosition);
            }
        }
    }
}
