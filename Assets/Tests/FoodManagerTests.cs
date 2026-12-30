using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FoodManagerTests
{
    private FoodManager foodManager;

    private class MockFoodInterface : IFoodInterface
    {
        public void UpdateFoodLabel(int foodCount) { }
    }

    [SetUp]
    public void Setup()
    {
        foodManager = new FoodManager(10, new MockFoodInterface());
    }

    [Test]
    public void AddFoodIncreasesFoodCount()
    {
        foodManager.AddFood(5);
        Assert.AreEqual(15, foodManager.FoodCount);
    }

    [Test]
    public void ConsumeFoodDecreasesFoodCount()
    {
        bool result = foodManager.ConsumeFood(5);
        Assert.IsTrue(result);
        Assert.AreEqual(5, foodManager.FoodCount);
    }

    [Test]
    public void ConsumeFoodFailsWhenNotEnoughFood()
    {
        bool result = foodManager.ConsumeFood(15);
        Assert.IsFalse(result);
        Assert.AreEqual(10, foodManager.FoodCount);
    }

    [Test]
    public void ConsumeFoodReachesZero()
    {
        bool result = foodManager.ConsumeFood(10);
        Assert.IsTrue(result);
        Assert.AreEqual(0, foodManager.FoodCount);
    }
}
