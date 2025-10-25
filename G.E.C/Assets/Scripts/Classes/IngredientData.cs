using UnityEngine;

[CreateAssetMenu(menuName = "Game/Ingredient Data")]
public class IngredientData : ScriptableObject
{
    [Header("Sprites")]
    public Sprite wholeSprite;
    public Sprite leftHalfSprite;
    public Sprite rightHalfSprite;

    [Header("Fragments Prefab")]
    public GameObject fragmentPrefab;

    [Header("Physics Settings")]
    public float scoreValue = 100f;

    [Header("VFX Settings")]
    public Color particleColor = Color.white;
}