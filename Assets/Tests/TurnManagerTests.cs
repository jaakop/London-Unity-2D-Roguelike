using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TurnManagerTests
{
    private TurnManager turnManager;

    [SetUp]
    public void SetUp()
    {
        turnManager = new TurnManager();
    }

    // A Test behaves as an ordinary method
    [Test]
    public void TurnManagerIsNotWaitingOnInit()
    {
        Assert.IsFalse(turnManager.Waiting);
    }

    [Test]
    public void TurnManagerTickInvokeTickEvent()
    {
        bool tickInvoked = false;
        turnManager.OnTick += () => tickInvoked = true;
        turnManager.Tick();
        Assert.IsTrue(tickInvoked);
    }
}
