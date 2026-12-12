using UnityEngine;

[CreateAssetMenu(fileName = "CraftRecipe", menuName = "Scriptable Objects/CraftRecipe")]
public class CraftRecipe : ScriptableObject
{
    [Tooltip("Уникальный ID рецепта")]
    public string recipeId;

    public ItemData inputA;
    public ItemData inputB;
    public ItemData result;
}