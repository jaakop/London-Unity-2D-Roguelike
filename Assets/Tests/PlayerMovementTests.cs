using NUnit.Framework;
using UnityEngine;
using Moq;

public class PlayerMovementTests
{
	private PlayerMovement playerMovement;
	private Mock<IBoard> boardMock;
	private Mock<ICharacterMover> characterMoverMock;
    private Mock<ITurnManager> turnManagerMock;

	[SetUp]
	public void SetUp()
	{
		boardMock = new Mock<IBoard>();
        characterMoverMock = new Mock<ICharacterMover>();
        turnManagerMock = new Mock<ITurnManager>();
        
        playerMovement = new PlayerMovement(boardMock.Object, characterMoverMock.Object, turnManagerMock.Object, new Vector2Int(1,1));
	}

    [Test]
    public void InitialPositionIsSetCorrectly()
    {
        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
        characterMoverMock.Verify(mover => mover.MoveImmediate(new Vector2Int(1, 1)), Times.Once);
    }

    [Test]
    public void MoveDoesNotUpdatePositionWhenCellIsNull()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns((CellData)null);
        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
    }

    [Test]
    public void MoveDoesNotUpdatePositionWhenCellIsNotPassable()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData(false));
        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
    }

	[Test]
	public void MoveUpdatesPositionWhenMovingRight()
	{
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData(true));
		playerMovement.Move(Vector2Int.right);

		Assert.AreEqual(new Vector2Int(2, 1), playerMovement.CellPosition);
	}

	[Test]
	public void MoveUpdatesPositionWhenMovingLeft()
	{
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData(true));  
		playerMovement.Move(Vector2Int.left);

		Assert.AreEqual(new Vector2Int(0, 1), playerMovement.CellPosition);
	}

    [Test]
    public void MoveUpdatesPositionWhenMovingUp()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData(true));
        playerMovement.Move(Vector2Int.up);

        Assert.AreEqual(new Vector2Int(1, 2), playerMovement.CellPosition);
    }

    [Test]
    public void MoveUpdatesPositionWhenMovingDown()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData(true));
        playerMovement.Move(Vector2Int.down);

        Assert.AreEqual(new Vector2Int(1, 0), playerMovement.CellPosition);
    }

    [Test]
    public void MoveDoesNotUpdatePositionWhenPlayerCantEnterCellObject()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(false);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData(true, cellObjectMock.Object));

        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
    } 

    [Test]
    public void MoveUpdatesPositionWhenPlayerCanEnterCellObject()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(true);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData(true, cellObjectMock.Object));

        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(2, 1), playerMovement.CellPosition);
    }

    [Test]
    public void MoveCallsPlayerEnteredOnCellObjectWhenPlayerCanEnter()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(true);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData(true, cellObjectMock.Object));

        playerMovement.Move(Vector2Int.right);

        cellObjectMock.Verify(cellObject => cellObject.PlayerEntered(), Times.Once);
    }

    [Test]
    public void MoveDoesNotCallPlayerEnteredOnCellObjectWhenPlayerCantEnter()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(false);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData(true, cellObjectMock.Object));

        playerMovement.Move(Vector2Int.right);

        cellObjectMock.Verify(cellObject => cellObject.PlayerEntered(), Times.Never);
    }
}