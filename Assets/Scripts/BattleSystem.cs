using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CombatManager : MonoBehaviour
{
    [Header("Точки спавна")]
    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;

    [Header("Масштаб персонажей")]
    public float spawnScale = 1.7f;

    [Header("UI")]
    public Button attackButton;
    public Button abilityButton;

    [Header("Полоски здоровья")]
    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public Vector3 healthBarOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Визуальные эффекты")]
    public GameObject floatingTextPrefab;
    public Transform canvasTransform;
    public Color damageColor = Color.red;
    public Color attackColor = Color.white;
    public Color abilityColor = Color.yellow;

    private GameObject currentPlayer;
    private GameObject currentEnemy;
    private Entity playerEntity;
    private EnemyEntity enemyEntity;
    private bool isPlayerTurn = true;
    private bool isBattleActive = true;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        LoadPlayer();
        LoadEnemy();

        if (attackButton != null)
            attackButton.onClick.AddListener(() => StartCoroutine(PlayerAttack()));

        if (abilityButton != null)
            abilityButton.onClick.AddListener(() => StartCoroutine(PlayerAbility()));
    }

    void Update()
    {
        if (!isPlayerTurn || !isBattleActive) return;

        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(PlayerAttack());
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            StartCoroutine(PlayerAbility());
        }
    }

    void LoadPlayer()
    {
        string characterName = PlayerPrefs.GetString("SelectedCharacter", "");
        GameObject prefabToSpawn = Resources.Load<GameObject>(characterName);

        if (prefabToSpawn == null) return;

        Vector3 spawnPos = playerSpawnPoint != null ? playerSpawnPoint.position : new Vector3(-3f, -1.5f, 0f);
        currentPlayer = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        currentPlayer.name = "Player_Battle";
        currentPlayer.transform.localScale = new Vector3(spawnScale, spawnScale, 1f);

        playerEntity = currentPlayer.GetComponent<Entity>();

        PlayerMovement movement = currentPlayer.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        if (playerHealthBar != null)
        {
            playerHealthBar.maxValue = playerEntity.maxHealth;
            playerHealthBar.value = playerEntity.currentHealth;
        }

        StartCoroutine(DisablePhysicsAfterFall(currentPlayer, 0.8f));
    }

    void LoadEnemy()
    {
        string enemyName = PlayerPrefs.GetString("CurrentEnemy", "");
        GameObject prefabToSpawn = Resources.Load<GameObject>(enemyName);

        if (prefabToSpawn == null) return;

        Vector3 spawnPos = enemySpawnPoint != null ? enemySpawnPoint.position : new Vector3(3f, 2f, 0f);
        currentEnemy = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        currentEnemy.name = "Enemy_Battle";
        currentEnemy.transform.localScale = new Vector3(spawnScale, spawnScale, 1f);

        SpriteRenderer sr = currentEnemy.GetComponent<SpriteRenderer>();
        if (sr != null) sr.flipX = true;

        enemyEntity = currentEnemy.GetComponent<EnemyEntity>();

        if (enemyHealthBar != null)
        {
            enemyHealthBar.maxValue = enemyEntity.maxHealth;
            enemyHealthBar.value = enemyEntity.currentHealth;
        }

        StartCoroutine(DisablePhysicsAfterFall(currentEnemy, 0.8f));
    }

    IEnumerator PlayerAttack()
    {
        if (!isPlayerTurn || !isBattleActive) yield break;

        isPlayerTurn = false;

        if (attackButton != null) attackButton.interactable = false;
        if (abilityButton != null) abilityButton.interactable = false;

        yield return StartCoroutine(playerEntity.AttackCoroutine());

        int damage = playerEntity.GetDamage();
        enemyEntity.TakeDamage(damage);

        UpdateHealthBars();

        if (enemyEntity.IsDead())
        {
            EndBattle(true);
            yield break;
        }

        StartCoroutine(EnemyAttack());
    }

    IEnumerator PlayerAbility()
    {
        if (!isPlayerTurn || !isBattleActive) yield break;

        isPlayerTurn = false;

        if (attackButton != null) attackButton.interactable = false;
        if (abilityButton != null) abilityButton.interactable = false;

        yield return StartCoroutine(playerEntity.AttackCoroutine());

        int damage = playerEntity.GetAbilityDamage();
        enemyEntity.TakeDamage(damage);

        UpdateHealthBars();

        if (enemyEntity.IsDead())
        {
            EndBattle(true);
            yield break;
        }

        StartCoroutine(EnemyAttack());
    }

    IEnumerator EnemyAttack()
    {
        yield return StartCoroutine(enemyEntity.AttackCoroutine());

        int damage = enemyEntity.GetDamage();
        playerEntity.TakeDamage(damage);

        UpdateHealthBars();

        if (playerEntity.IsDead())
        {
            EndBattle(false);
            yield break;
        }

        isPlayerTurn = true;

        if (attackButton != null) attackButton.interactable = true;
        if (abilityButton != null) abilityButton.interactable = true;
    }

    void UpdateHealthBars()
    {
        if (playerHealthBar != null)
            playerHealthBar.value = playerEntity.currentHealth;
        if (enemyHealthBar != null)
            enemyHealthBar.value = enemyEntity.currentHealth;
    }

    void EndBattle(bool playerWon)
    {
        isBattleActive = false;

        if (playerWon)
        {
            int currentRoom = PlayerPrefs.GetInt("CurrentRoom", 0);
            PlayerPrefs.SetInt($"RoomCompleted_{currentRoom}", 1);
            PlayerPrefs.SetInt("PlayerHealth", playerEntity.currentHealth);
            PlayerPrefs.Save();


            int totalRooms = 3;
            int completedCount = 0;
            for (int i = 0; i < totalRooms; i++)
            {
                if (PlayerPrefs.GetInt($"RoomCompleted_{i}", 0) == 1)
                    completedCount++;
            }

            if (completedCount >= totalRooms)
            {

                StartCoroutine(ReturnToMenuAfterDelay(2f));
                return;
            }


            string previousScene = PlayerPrefs.GetString("PreviousScene", "Scene_Map");
            StartCoroutine(ReturnToPreviousSceneAfterDelay(2f, previousScene));
        }
        else
        {
            StartCoroutine(ReturnToMenuAfterDelay(3f));
        }

        if (attackButton != null) attackButton.interactable = false;
        if (abilityButton != null) abilityButton.interactable = false;
    }

    IEnumerator ReturnToPreviousSceneAfterDelay(float delay, string sceneName)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator ReturnToMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Scene_Menu");
    }

    IEnumerator DisablePhysicsAfterFall(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj == null) yield break;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;
        }
    }
}