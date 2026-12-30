using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Moq;

public class FoodManagerTests
{
    private FoodManager foodManager;
    private Mock<IFoodInterface> foodInterface;

    [SetUp]
    public void Setup()
    {
        foodInterface = new Mock<IFoodInterface>();
        foodManager = new FoodManager(10, foodInterface.Object);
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

    [Test]
    public void ConstructorUpdatesFoodLabelWithInitialAmount()
    {
        foodInterface.Verify(m => m.UpdateFoodLabel(10), Times.Once);
        foodInterface.VerifyNoOtherCalls();
    }

    [Test]
    public void AddFoodUpdatesFoodLabelWithNewAmount()
    {
        foodManager.AddFood(5);

        foodInterface.Verify(m => m.UpdateFoodLabel(10), Times.Once);
        foodInterface.Verify(m => m.UpdateFoodLabel(15), Times.Once);
        foodInterface.VerifyNoOtherCalls();
    }

    [TestCase(5u, 5)]
    [TestCase(10u, 0)]
    public void ConsumeFoodUpdatesFoodLabelWithRemainingAmount(uint amount, int expected)
    {
        foodManager.ConsumeFood(amount);

        foodInterface.Verify(m => m.UpdateFoodLabel(10), Times.Once);
        foodInterface.Verify(m => m.UpdateFoodLabel(expected), Times.Once);
        foodInterface.VerifyNoOtherCalls();
    }

    [Test]
    public void ConsumeFoodDoesNotUpdateFoodLabelWhenNotEnoughFood()
    {
        foodManager.ConsumeFood(15);

        foodInterface.Verify(m => m.UpdateFoodLabel(10), Times.Once);
        foodInterface.VerifyNoOtherCalls();
    }
}
