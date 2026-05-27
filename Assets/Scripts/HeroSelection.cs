using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class HeroSelection : MonoBehaviour
{
    [Header("Панельки персонажей")]
    public GameObject warriorPanel;
    public GameObject magePanel;

    void Start()
    {
        AddEventTrigger(warriorPanel, () => SelectCharacter("Warrior"));
        AddEventTrigger(magePanel, () => SelectCharacter("Mage"));
    }

    void AddEventTrigger(GameObject panel, System.Action action)
    {
        EventTrigger trigger = panel.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = panel.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => { action(); });
        trigger.triggers.Add(entry);
    }

    void SelectCharacter(string characterName)
    {
        PlayerPrefs.SetString("SelectedCharacter", characterName);
        Debug.Log($"Выбран персонаж: {characterName}");
        SceneManager.LoadScene("Scene_Map");
    }
}