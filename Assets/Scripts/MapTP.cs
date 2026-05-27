using UnityEngine;
using UnityEngine.SceneManagement;

public class MapTeleport : MonoBehaviour
{
    [Header("Куда телепортировать")]
    public string targetSceneName = "Scene_Map2";
    public string targetSpawnPoint = "Start";

    [Header("Визуал")]
    public GameObject teleportEffect;
    public string requiredItem;

    [Header("Настройки")]
    public bool showDebugLogs = true;
    public float teleportDelay = 0f;

    private bool isTeleporting = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isTeleporting) return;

        if (other.CompareTag("Player"))
        {

            if (!string.IsNullOrEmpty(requiredItem))
            {
                Debug.Log($"Для телепорта нужен предмет: {requiredItem}");
                return;
            }

            if (showDebugLogs)
                Debug.Log($"Телепорт из {gameObject.name} в {targetSceneName}, точка: {targetSpawnPoint}");


            if (teleportEffect != null)
            {
                Instantiate(teleportEffect, transform.position, Quaternion.identity);
            }


            PlayerPrefs.SetString("TargetSpawnPoint", targetSpawnPoint);
            PlayerPrefs.SetFloat("LastPlayerPosX", other.transform.position.x);
            PlayerPrefs.SetFloat("LastPlayerPosY", other.transform.position.y);
            PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
            PlayerPrefs.Save();

            if (teleportDelay > 0)
            {
                isTeleporting = true;
                Invoke(nameof(DoTeleport), teleportDelay);
            }
            else
            {
                SceneManager.LoadScene(targetSceneName);
            }
        }
    }

    void DoTeleport()
    {
        SceneManager.LoadScene(targetSceneName);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.DrawWireCube(transform.position + (Vector3)col.offset, col.size);
        }

        // Рисуем стрелку направления
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * 2f);
        Gizmos.DrawLine(transform.position + Vector3.right * 2f, transform.position + Vector3.right * 1.5f + Vector3.up * 0.5f);
        Gizmos.DrawLine(transform.position + Vector3.right * 2f, transform.position + Vector3.right * 1.5f + Vector3.down * 0.5f);
    }
}