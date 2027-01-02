using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, ICharacterMover
{
    private PlayerMovement m_PlayerMovement;
    private BoardManager m_Board;
    private Vector2Int m_CellPosition;
    private bool m_IsMoving;
    private Vector3 m_MoveTarget;
    private Animator m_Animator;

    public Vector2Int Cell => m_PlayerMovement.CellPosition;

    [SerializeField]
    private float MoveSpeed = 1;

    private bool m_IsGameOver;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public void Init()
    {
        m_IsGameOver = false;
    }

    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;
        m_PlayerMovement = new PlayerMovement(m_Board, this, GameManager.Instance.TurnManager, cell);
    }

    public void MoveImmediate(Vector2Int cell)
    {
        m_IsMoving = false;
        transform.position = m_Board.CellToWorld(cell);
    }

    public void MoveSmooth(Vector2Int cell)
    {
        m_IsMoving = true;
        m_MoveTarget = m_Board.CellToWorld(cell);
    }

    private void MoveTo(Vector2Int cell, bool immediate)
    {
        m_CellPosition = cell;

        if (immediate)
        {
            m_IsMoving = false;
            transform.position = m_Board.CellToWorld(m_CellPosition);
        }
        else
        {
            m_IsMoving = true;
            m_MoveTarget = m_Board.CellToWorld(m_CellPosition);
        }
        
        m_Animator.SetBool("Moving", m_IsMoving);
    }


    private void Update()
    {
        if(GameManager.Instance.TurnManager.Waiting)
        {
            return;
        }
        
        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);

            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                m_Animator.SetBool("Moving", false);
                var cellData = m_Board.GetCellData(m_CellPosition);
                if (cellData.ContainedObject != null)
                    cellData.ContainedObject.PlayerEntered();
            }

            return;
        }

        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }

            return;
        }
        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            m_PlayerMovement.Move(Vector2Int.up);
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            m_PlayerMovement.Move(Vector2Int.down);
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            m_PlayerMovement.Move(Vector2Int.right);
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            m_PlayerMovement.Move(Vector2Int.left);
        }

        if (hasMoved)
        {
            //check if the new position is passable, then move there if it is.
            CellData cellData = m_Board.GetCellData(newCellTarget);

            if (cellData != null && cellData.Passable)
            {
                GameManager.Instance.TurnManager.Tick();

                if (cellData.ContainedObject == null)
                {
                    MoveTo(newCellTarget, false);
                }
                else if (cellData.ContainedObject.PlayerWantsToEnter())
                {
                    MoveTo(newCellTarget, false);
                    cellData.ContainedObject.PlayerEntered();
                }
                else
                {
                    m_Animator.SetTrigger("Attack");
                }
            }
        }
    }
    public void GameOver()
    {
        m_IsGameOver = true;
    }
}
