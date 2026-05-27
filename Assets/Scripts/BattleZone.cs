using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Door : MonoBehaviour
{
    [Header("Настройки")]
    public int roomIndex = 0;
    public GameObject enemyPrefab;
    public string zoneName = "Комната боя";

    private Animator animator;
    private bool isPlayerNear = false;
    private bool isOpening = false;
    private bool isCompleted = false;
    private bool canInteract = false;
    private Collider2D doorCollider;

    void Start()
    {
        animator = GetComponent<Animator>();
        doorCollider = GetComponent<Collider2D>();

        isCompleted = PlayerPrefs.GetInt($"RoomCompleted_{roomIndex}", 0) == 1;
        if (isCompleted)
        {

            MakeDoorInactive();
            return;
        }

        if (animator != null)
        {
            animator.ResetTrigger("Open");
        }

        Invoke(nameof(EnableInteraction), 0.5f);
    }

    void MakeDoorInactive()
    {

        if (doorCollider != null)
            doorCollider.enabled = false;


        canInteract = false;
        isCompleted = true;



    }

    void EnableInteraction()
    {
        canInteract = true;
    }

    void Update()
    {
        if (!isCompleted && isPlayerNear && !isOpening && canInteract && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(OpenDoorAndWait());
        }
    }

    IEnumerator OpenDoorAndWait()
    {
        isOpening = true;
        canInteract = false;

        if (doorCollider != null)
            doorCollider.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Open");

            yield return null;

            float animLength = 0.5f;
            AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
            {
                animLength = clipInfo[0].clip.length;
                Debug.Log($"Длительность анимации двери: {animLength}");
            }

            yield return new WaitForSeconds(animLength);
        }

        StartBattle();
    }

    void StartBattle()
    {
        PlayerPrefs.SetString("PreviousScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Entity playerEntity = player.GetComponent<Entity>();
            if (playerEntity != null)
            {
                string prefabName = "";
                if (playerEntity.unitName == "Воин" || playerEntity.unitName == "Warrior")
                    prefabName = "Warrior";
                else if (playerEntity.unitName == "Маг" || playerEntity.unitName == "Mage")
                    prefabName = "Mage";
                else
                    prefabName = "Warrior";

                PlayerPrefs.SetString("SelectedCharacter", prefabName);
                PlayerPrefs.SetInt("PlayerHealth", playerEntity.currentHealth);
                PlayerPrefs.SetFloat("PlayerPosX", player.transform.position.x);
                PlayerPrefs.SetFloat("PlayerPosY", player.transform.position.y);
            }
        }

        if (enemyPrefab != null)
        {
            PlayerPrefs.SetString("CurrentEnemy", enemyPrefab.name);
        }

        PlayerPrefs.SetInt("CurrentRoom", roomIndex);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Scene_battle");
    }

    void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player") && !isCompleted && !isOpening)
    {

        bool isRoomCompleted = PlayerPrefs.GetInt($"RoomCompleted_{roomIndex}", 0) == 1;

        if (isRoomCompleted)
        {
            Debug.Log($"Комната {roomIndex} уже пройдена, дверь закрыта");
            return;
        }

        isPlayerNear = true;
        Debug.Log($"Нажмите E, чтобы войти в {zoneName}");
    }
}

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.DrawWireCube(transform.position + (Vector3)col.offset, col.size);
        }
    }
}