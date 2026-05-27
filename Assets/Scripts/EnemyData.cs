using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Внешность")]
    public string enemyName;
    public Sprite battleSprite;

    [Header("Характеристики")]
    public int maxHealth = 15;
    public int damage = 4;
    public int defense = 1;

    [Header("Награда")]
    public int expReward = 10;
}
