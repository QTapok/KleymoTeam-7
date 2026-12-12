using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))] // Теперь это SpriteRenderer, а не Image!
public class WallProgression : MonoBehaviour
{
    [Header("Идентификатор")]
    [SerializeField] private string wallId = "tunnel_wall";

    [Header("Настройки этапов")]
    [SerializeField] private List<ItemData> requiredItemsPerStage = new List<ItemData>();
    [SerializeField] private List<Sprite> stageSprites = new List<Sprite>();

    [Header("Маскировка")]
    [SerializeField] private ItemData coverItem;
    [SerializeField] private Sprite coveredSprite;

    [Header("Опционально")]
    [SerializeField] private AudioClip digSound;
    [SerializeField] private GameObject dustEffect;

    private SpriteRenderer _renderer;
    private int _currentStage = 0;
    private bool _isCovered = false;

    private string StageKey => $"wall_stage_{wallId}";
    private string CoverKey => $"wall_covered_{wallId}";

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        SaveManager.OnDataApplied += RefreshFromSave;
        RefreshFromSave();
    }

    private void OnDisable()
    {
        SaveManager.OnDataApplied -= RefreshFromSave;
    }

    /// <summary>
    /// Публичный метод для вызова из InventorySlot или EventSys
    /// </summary>
    public void TryInteract(ItemData usedItem)
    {
        if (usedItem == null) return;

        // Логика маскировки
        if (usedItem == coverItem)
        {
            ToggleCover();
            return;
        }

        // Если закрыто - копать нельзя
        if (_isCovered)
        {
            Debug.Log("[Wall] Сначала снимите плакат!");
            return;
        }

        // Проверка этапа
        if (_currentStage >= requiredItemsPerStage.Count)
        {
            Debug.Log("[Wall] Дыра уже готова!");
            return;
        }

        ItemData required = requiredItemsPerStage[_currentStage];
        if (usedItem == required)
        {
            AdvanceStage();
        }
        else
        {
            Debug.Log($"[Wall] Для этапа {_currentStage + 1} нужен: {required?.title}");
        }
    }

    private void AdvanceStage()
    {
        _currentStage++;
        UpdateFlag(StageKey, _currentStage.ToString());
        ApplyVisual();
        PlayEffects();

        ItemData usedItem = InventorySlot.DraggedItem;
        if (usedItem != null && Inventory.Instance != null)
        {
            Inventory.Instance.Remove(usedItem);
            Debug.Log($"[Wall] Предмет '{usedItem.title}' израсходован.");
        }

        if (_currentStage >= requiredItemsPerStage.Count)
        {
            Debug.Log("[Wall] Туннель готов к побегу!");
        }
    }

    private void ToggleCover()
    {
        _isCovered = !_isCovered;
        if (_isCovered) GameState.Instance.flags.Add(CoverKey);
        else GameState.Instance.flags.Remove(CoverKey);

        ApplyVisual();

        Debug.Log(_isCovered ? "[Wall] Плакат повешен." : "[Wall] Плакат снят.");
    }

    private void RefreshFromSave()
    {
        if (GameState.Instance == null) return;

        _currentStage = 0;
        foreach (var flag in GameState.Instance.flags)
        {
            if (flag.StartsWith(StageKey))
            {
                string[] parts = flag.Split('_');
                if (int.TryParse(parts[parts.Length - 1], out int savedStage))
                    _currentStage = savedStage;
            }
        }

        _isCovered = GameState.Instance.flags.Contains(CoverKey);
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        if (_renderer == null) return;

        Sprite targetSprite;
        if (_isCovered)
        {
            targetSprite = coveredSprite != null ? coveredSprite :
                           stageSprites[Mathf.Clamp(_currentStage, 0, stageSprites.Count - 1)];
        }
        else
        {
            targetSprite = stageSprites[Mathf.Clamp(_currentStage, 0, stageSprites.Count - 1)];
        }

        _renderer.sprite = targetSprite;
    }

    private void PlayEffects()
    {
        if (digSound != null) AudioSource.PlayClipAtPoint(digSound, transform.position);
        if (dustEffect != null) Instantiate(dustEffect, transform.position, Quaternion.identity);
    }

    // Статические методы для EventSys остаются прежними
    public static bool IsWallCovered(string id) =>
        GameState.Instance != null && GameState.Instance.flags.Contains($"wall_covered_{id}");

    public static int GetWallStage(string id)
    {
        if (GameState.Instance == null) return 0;
        foreach (var flag in GameState.Instance.flags)
        {
            if (flag.StartsWith($"wall_stage_{id}"))
            {
                string[] parts = flag.Split('_');
                if (int.TryParse(parts[parts.Length - 1], out int stage)) return stage;
            }
        }
        return 0;
    }

    private void UpdateFlag(string keyPrefix, string value)
    {
        if (GameState.Instance == null) return;
        GameState.Instance.flags.RemoveWhere(f => f.StartsWith(keyPrefix));
        GameState.Instance.flags.Add($"{keyPrefix}_{value}");
    }
}