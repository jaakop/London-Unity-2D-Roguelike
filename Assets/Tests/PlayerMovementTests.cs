using NUnit.Framework;
using UnityEngine;
using Moq;

public class PlayerMovementTests
{
	private PlayerMovement playerMovement;
	private Mock<IBoard> boardMock;

	[SetUp]
	public void SetUp()
	{
		boardMock = new Mock<IBoard>();
        playerMovement = new PlayerMovement(boardMock.Object, new Vector2Int(1,1));
	}

    [Test]
    public void InitialPositionIsSetCorrectly()
    {
        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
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
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData { Passable = false });
        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
    }

	[Test]
	public void MoveUpdatesPositionWhenMovingRight()
	{
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData { Passable = true });
		playerMovement.Move(Vector2Int.right);

		Assert.AreEqual(new Vector2Int(2, 1), playerMovement.CellPosition);
	}

	[Test]
	public void MoveUpdatesPositionWhenMovingLeft()
	{
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData { Passable = true });  
		playerMovement.Move(Vector2Int.left);

		Assert.AreEqual(new Vector2Int(0, 1), playerMovement.CellPosition);
	}

    [Test]
    public void MoveUpdatesPositionWhenMovingUp()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData { Passable = true });
        playerMovement.Move(Vector2Int.up);

        Assert.AreEqual(new Vector2Int(1, 2), playerMovement.CellPosition);
    }

    [Test]
    public void MoveUpdatesPositionWhenMovingDown()
    {
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>())).Returns(new CellData { Passable = true });
        playerMovement.Move(Vector2Int.down);

        Assert.AreEqual(new Vector2Int(1, 0), playerMovement.CellPosition);
    }

    [Test]
    public void MoveDoesNotUpdatePositionWhenPlayerCantEnterCellObject()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(false);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData { Passable = true, ContainedObject = cellObjectMock.Object });

        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(1, 1), playerMovement.CellPosition);
    } 

    [Test]
    public void MoveUpdatesPositionWhenPlayerCanEnterCellObject()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(true);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData { Passable = true, ContainedObject = cellObjectMock.Object });

        playerMovement.Move(Vector2Int.right);

        Assert.AreEqual(new Vector2Int(2, 1), playerMovement.CellPosition);
    }

    [Test]
    public void MoveCallsPlayerEnteredOnCellObjectWhenPlayerCanEnter()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(true);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData { Passable = true, ContainedObject = cellObjectMock.Object });

        playerMovement.Move(Vector2Int.right);

        cellObjectMock.Verify(cellObject => cellObject.PlayerEntered(), Times.Once);
    }

    [Test]
    public void MoveDoesNotCallPlayerEnteredOnCellObjectWhenPlayerCantEnter()
    {
        var cellObjectMock = new Mock<ICellObject>();
        cellObjectMock.Setup(cellObject => cellObject.PlayerWantsToEnter()).Returns(false);
        boardMock.Setup(b => b.GetCellData(It.IsAny<Vector2Int>()))
            .Returns(new CellData { Passable = true, ContainedObject = cellObjectMock.Object });

        playerMovement.Move(Vector2Int.right);

        cellObjectMock.Verify(cellObject => cellObject.PlayerEntered(), Times.Never);
    }
}