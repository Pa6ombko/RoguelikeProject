using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Префабы персонажей")]
    public GameObject warriorPrefab;
    public GameObject magePrefab;

    [Header("Точки спавна")]
    public Transform defaultSpawnPoint;
    public Transform[] customSpawnPoints;

    void Start()
    {
        LoadCharacter();
    }

    void LoadCharacter()
    {

        string selectedCharacter = PlayerPrefs.GetString("SelectedCharacter", "Warrior");

        GameObject prefabToSpawn = null;

        if (selectedCharacter == "Warrior")
        {
            prefabToSpawn = warriorPrefab;
            Debug.Log("Загружаем ВОИНА");
        }
        else if (selectedCharacter == "Mage")
        {
            prefabToSpawn = magePrefab;
            Debug.Log("Загружаем МАГА");
        }
        else
        {
            prefabToSpawn = warriorPrefab;
        }


        GameObject oldPlayer = GameObject.Find("MapPlayer");
        if (oldPlayer != null)
            Destroy(oldPlayer);


        Transform spawnPoint = defaultSpawnPoint;

        if (PlayerPrefs.HasKey("TargetSpawnPoint"))
        {
            string spawnName = PlayerPrefs.GetString("TargetSpawnPoint");
            foreach (Transform point in customSpawnPoints)
            {
                if (point.name == spawnName)
                {
                    spawnPoint = point;
                    Debug.Log($"Используем точку спавна: {spawnName}");
                    break;
                }
            }
            PlayerPrefs.DeleteKey("TargetSpawnPoint");
        }


        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject newPlayer = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        newPlayer.name = "MapPlayer";
        newPlayer.tag = "Player";

        Debug.Log($"Игрок создан на позиции: {spawnPos}");
    }
}