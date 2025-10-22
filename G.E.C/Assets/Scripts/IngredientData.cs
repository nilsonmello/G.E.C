using UnityEngine;

[CreateAssetMenu(menuName = "Game/Ingredient Data")]
public class IngredientData : ScriptableObject
{
    [Header("Sprites")]
    public Sprite wholeSprite;
    public Sprite leftHalfSprite;
    public Sprite rightHalfSprite;

    [Header("Fragments Prefab (optional)")]
    public GameObject fragmentPrefab;

    [Header("Physics Settings")]
    public float scoreValue = 100f;
}
