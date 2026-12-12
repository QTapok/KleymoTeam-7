using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class ClickHandler : MonoBehaviour
{
    private void Update()
    {
        if (Mouse.current == null) return;

        // === ПРОВЕРКА: НЕ КЛИКАЕМ ЛИ МЫ ПО UI? ===
        // Если курсор над любым UI-элементом (инвентарь, кнопки), 
        // игнорируем взаимодействие с 2D-миром
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        // ============================================

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // --- ЛЕВЫЙ КЛИК: Осмотр или завершение дропа ---
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (InventorySlot.DraggedItem == null) // Только если НЕ тащим предмет
            {
                RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
                if (hit.collider != null)
                {
                    // 1. Сначала проверяем триггер побега
                    if (hit.collider.TryGetComponent<EscapeTrigger>(out var escape))
                    {
                        escape.TryEscape();
                        return; // Важно! Чтобы не сработал ICheckable ниже
                    }

                    // 2. Потом обычный осмотр
                    if (hit.collider.TryGetComponent<ICheckable>(out var checkable))
                    {
                        checkable.TellAbout();
                    }
                }
            }
        }

        // --- ПРАВЫЙ КЛИК: Подобрать / Использовать предмет ---
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
            if (hit.collider == null) return;

            // 1. Попытка подобрать
            if (hit.collider.TryGetComponent<IPickable>(out var pickable))
            {
                pickable.TryPickUp();
                return;
            }

            // 2. Попытка использовать выбранный предмет
            if (hit.collider.TryGetComponent<IUsable>(out var usable))
            {
                if (Inventory.Instance.SelectedItem != null)
                {
                    usable.TryUse(Inventory.Instance.SelectedItem);
                }
            }
        }
    }
}