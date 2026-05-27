using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class Entity : MonoBehaviour
{
    [Header("Основная информация")]
    public string unitName = "Персонаж";
    public Sprite unitSprite;

    [Header("Характеристики")]
    public int maxHealth = 20;
    public int damage = 5;
    public int defense = 2;

    [Header("Способность")]
    public string abilityName = "Сильный удар";
    public int abilityDamageBonus = 5;

    [Header("Состояние")]
    public int currentHealth;

    protected SpriteRenderer spriteRenderer;
    protected Animator animator;
    private bool isDead = false;
    private bool isAttacking = false;
    private float attackDuration = 0.5f;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;

        if (spriteRenderer != null && unitSprite != null)
            spriteRenderer.sprite = unitSprite;

        if (animator != null)
        {
            animator.SetInteger("State", 0);
        }
    }

    public virtual void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        int actualDamage = Mathf.Max(1, damageAmount - defense);
        currentHealth -= actualDamage;

        Debug.Log($"{unitName} получил {actualDamage} урона. Осталось здоровья: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(PlayHitAnimation());
    }

    IEnumerator PlayHitAnimation()
    {
        if (animator != null)
        {
            animator.SetInteger("State", 5);
        }

        yield return null;

        float hitDuration = 0.3f;
        if (animator != null)
        {
            AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
            {
                hitDuration = clipInfo[0].clip.length;
            }
        }

        yield return new WaitForSeconds(hitDuration);

        if (!isDead && animator != null)
        {
            animator.SetInteger("State", 0);
        }
    }

    public IEnumerator AttackCoroutine()
    {
        if (isAttacking || isDead) yield break;

        isAttacking = true;

        if (animator != null)
        {
            animator.SetInteger("State", 3);
        }

        yield return null;

        if (animator != null)
        {
            AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
            {
                attackDuration = clipInfo[0].clip.length;
            }
        }

        yield return new WaitForSeconds(attackDuration);

        if (animator != null && !isDead)
        {
            animator.SetInteger("State", 0);
        }

        isAttacking = false;
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"{unitName} погиб!");

        if (animator != null)
        {
            animator.SetInteger("State", 6);
        }
    }

    public int GetDamage()
    {
        return damage;
    }

    public int GetAbilityDamage()
    {
        return damage + abilityDamageBonus;
    }

    public string GetAbilityName()
    {
        return abilityName;
    }

    public bool IsDead()
    {
        return isDead;
    }


}