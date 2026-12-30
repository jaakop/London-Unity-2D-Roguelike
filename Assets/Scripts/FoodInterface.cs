
using UnityEngine;
using UnityEngine.UIElements;

public class FoodInterface : MonoBehaviour, IFoodInterface
{
    private Label m_FoodLabel;

    public void Initialize(UIDocument uiDoc)
    {
        m_FoodLabel = uiDoc.rootVisualElement.Q<Label>("FoodLabel");
    }

    public void UpdateFoodLabel(int foodCount)
    {
        // Implement the logic to update the food label here
        m_FoodLabel.text = "Food : " + foodCount;
    }
}