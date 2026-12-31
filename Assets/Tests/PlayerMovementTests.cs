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
}