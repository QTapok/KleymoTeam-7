using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscapeZone : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [Header("Условия победы")]
    [Tooltip("Список ID стен, которые должны быть активированы для побега")]
    [SerializeField] private string[] requiredWallIds;

    [Tooltip("Если true — предмет нужно перетащить; если false — достаточно клика при выполнении условий")]
    [SerializeField] private bool requireDrop = true;

    [Tooltip("Предмет, который нужно перетащить сюда для финального побега (если requireDrop = true)")]
    [SerializeField] private ItemData escapeItem;

    [Header("Переход")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float delayBeforeTransition = 1.5f;

    [Header("Опционально")]
    [SerializeField] private GameObject victoryPanel;

    private bool _victoryTriggered;

    public void OnDrop(PointerEventData eventData)
    {
        if (_victoryTriggered) return;
        if (!requireDrop) return;

        ItemData dragged = InventorySlot.DraggedItem;
        if (dragged == null) return;

        if (escapeItem != null && dragged == escapeItem && AreAllWallsActivated())
        {
            TriggerVictory();
        }
        else
        {
            Debug.Log("[Escape] Условия побега не выполнены или не тот предмет");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_victoryTriggered) return;
        if (requireDrop) return;

        if (AreAllWallsActivated())
        {
            TriggerVictory();
        }
    }

    private bool AreAllWallsActivated()
    {
        if (requiredWallIds == null || requiredWallIds.Length == 0) return true;

        foreach (var id in requiredWallIds)
        {
            if (GameState.Instance == null || !GameState.Instance.flags.Contains($"wall_activated_{id}"))
            {
                return false;
            }
        }
        return true;
    }

    private void TriggerVictory()
    {
        _victoryTriggered = true;
        Debug.Log("Побег");

        if (GameState.Instance != null && !GameState.Instance.flags.Contains("escaped"))
        {
            GameState.Instance.flags.Add("escaped");
        }

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (SaveManager.Instance != null && SaveManager.Instance.CurrentSlot >= 0)
            SaveManager.Instance.SaveCurrent();

        Invoke(nameof(LoadMainMenu), delayBeforeTransition);
    }

    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}