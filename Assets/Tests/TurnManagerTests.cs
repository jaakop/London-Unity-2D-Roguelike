using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TurnManagerTests
{
    // A Test behaves as an ordinary method
    [Test]
    public void TurnManagerIsNotWaitingOnInit()
    {
        TurnManager turnManager = new TurnManager();
        Assert.IsFalse(turnManager.Waiting);
    }

    [Test]
    public void TurnManagerTickInvokeTickEvent()
    {
        TurnManager turnManager = new TurnManager();
        
        bool tickInvoked = false;
        turnManager.OnTick += () => tickInvoked = true;
        turnManager.Tick();
        Assert.IsTrue(tickInvoked);
    }
}
