using UnityEngine;
[CreateAssetMenu(fileName = "Event", menuName = "Prison/GameEvent")]
public class GameEvent : ScriptableObject
{
    [Header("ID")]
    public string id;
    public string displayName;
    [TextArea] public string description;

    [Header("Условие")]
    public EventTrigger trigger = EventTrigger.Random;

    [Tooltip("Час в расписании")]
    public int scheduleHour = 6;

    [Tooltip("Случайный час от и до")]
    public int minHour = 6;
    public int maxHour = 22;

    [Tooltip("Шанс срабатывания")]
    [Range(0f, 1f)] public float chancePerHour = 0.05f;

    [Tooltip("T/F один раз в день")]
    public bool oncePerDay = true;

    [Header("Условия")]
    [Tooltip("Требуемая локация")]
    public string requiredLocation;

    [Tooltip("воля для срабатывания")] 
    public int minWill = 0;

    [Header("Эффект")]
    public EventEffect effect = EventEffect.None;

    [Tooltip("id предмета")]
    public string itemId;

    [Tooltip("на сколько изменить")]
    public int valueDelta = 0;

    public string customParam;

    [Header("Проверка стены")]
    [Tooltip("ID стены для проверки")]
    public string requiredWallId;

    [Tooltip("Требуется ли, чтобы стена была закрыта плакатом?")]
    public bool requireWallCovered;

    [Tooltip("Минимальный этап стены для срабатывания")]
    public int requiredMinStage;
}
public enum EventTrigger
{
    Random,
    Schedule,
    Manual
}
public enum EventEffect
{
    None,
    RemoveAllItems,
    AddItem,
    ChangeWill,
    ChangeHealth,
    ChangeReputation,
    ConfineToIsolation,
    Custom
}
