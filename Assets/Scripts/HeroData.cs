using UnityEngine;

[CreateAssetMenu(fileName = "New Hero", menuName = "Scriptable Objects/Hero Data")]
public class HeroData : ScriptableObject
{
[Header("Основная информация")]
public string heroName;
public Sprite icon;
public Sprite battleSprite;

[Header("Характеристки")]
public int maxHealth = 20;
public int damage = 5;


[Header("Способности")]
public string abilityName = "Сильный удар";
public int abilityDamageBonus = 5;
}
