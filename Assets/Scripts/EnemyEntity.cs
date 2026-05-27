using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyEntity : MonoBehaviour
{
    [Header("Основная информация")]
    public string enemyName = "Враг";
    public Sprite enemySprite;

    [Header("Характеристики")]
    public int maxHealth = 15;
    public int damage = 5;
    public int defense = 1;

    [Header("Награда")]
    public int experienceReward = 10;

    [Header("Состояние")]
    public int currentHealth;

    protected SpriteRenderer spriteRenderer;
    protected Animator animator;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isTakingDamage = false;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;

        if (spriteRenderer != null && enemySprite != null)
            spriteRenderer.sprite = enemySprite;

        if (animator != null)
        {
            animator.SetInteger("State", 0);
        }
    }

    public virtual void TakeDamage(int damageAmount)
    {
        if (isDead || isTakingDamage) return;

        int actualDamage = Mathf.Max(1, damageAmount - defense);
        currentHealth -= actualDamage;

        Debug.Log($"{enemyName} получил {actualDamage} урона. Осталось здоровья: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(PlayHitAnimation());
    }

    IEnumerator PlayHitAnimation()
    {
        isTakingDamage = true;

        if (isAttacking)
        {
            isAttacking = false;
        }

        if (animator != null)
        {
            animator.SetInteger("State", 2);
        }

        yield return null;

        float hitDuration = 0.5f;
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

        isTakingDamage = false;
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"{enemyName} повержен! +{experienceReward} опыта");

        if (animator != null)
        {
            animator.SetInteger("State", 3);
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
    }

    public IEnumerator AttackCoroutine()
    {
        if (isDead) yield break;

        while (isTakingDamage)
        {
            yield return null;
        }

        if (isAttacking) yield break;

        isAttacking = true;

        if (animator != null)
        {
            animator.SetInteger("State", 1);
        }

        yield return null;

        float attackDuration = 0.5f;
        if (animator != null)
        {
            AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
            {
                attackDuration = clipInfo[0].clip.length;
            }
        }

        yield return new WaitForSeconds(attackDuration);

        if (animator != null && !isDead && !isTakingDamage)
        {
            animator.SetInteger("State", 0);
        }

        isAttacking = false;
    }

    public int GetDamage()
    {
        return damage;
    }

    public bool IsDead()
    {
        return isDead;
    }
}