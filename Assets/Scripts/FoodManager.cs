using UnityEngine;

public class FoodManager
{
    private uint foodCount;

    public uint FoodCount => foodCount;

    public FoodManager(uint initialFoodAmount)
    {
        foodCount = initialFoodAmount;
    }

    public void AddFood(uint amount)
    {
        foodCount += amount;
    }

    public bool ConsumeFood(uint amount)
    {
        if (amount > foodCount)
        {
            return false;
        }
        
        foodCount -= amount;
        return true;
    }
}
