using UnityEngine;

public class GameReset : MonoBehaviour
{
    void Start()
    {
        // Сбрасываем прогресс комнат при запуске игры
        PlayerPrefs.DeleteKey("CurrentRoomIndex");

        // Сбрасываем все комнаты (если их много)
        for (int i = 0; i < 10; i++) // 10 комнат максимум
        {
            PlayerPrefs.DeleteKey($"RoomCompleted_{i}");
        }

        // Сбрасываем здоровье игрока
        PlayerPrefs.DeleteKey("PlayerHealth");

        PlayerPrefs.Save();

        Debug.Log("Прогресс игры сброшен при запуске!");
    }
}