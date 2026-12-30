using UnityEngine;

public class FoodManager
{
    private uint foodCount;
    private IFoodInterface m_FoodInterface;

    public uint FoodCount => foodCount;

    public FoodManager(uint initialFoodAmount, IFoodInterface foodInterface)
    {
        foodCount = initialFoodAmount;
        m_FoodInterface = foodInterface;    
        m_FoodInterface.UpdateFoodLabel((int)foodCount);
    }

    public void AddFood(uint amount)
    {
        foodCount += amount;
        m_FoodInterface.UpdateFoodLabel((int)foodCount);
    }

    public bool ConsumeFood(uint amount)
    {
        if (amount > foodCount)
        {
            return false;
        }
        
        foodCount -= amount;
        m_FoodInterface.UpdateFoodLabel((int)foodCount);
        return true;
    }
}
