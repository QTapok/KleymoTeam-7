using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class EscapeTrigger : MonoBehaviour
{
    [Header("Õ‡ÒÚÓÈÍË")]
    [SerializeField] private string wallId = "tunnel_wall";
    [SerializeField] private int requiredStage = 4;         
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("ŒÔˆËÓÌ‡Î¸ÌÓ")]
    //[SerializeField] private GameObject victoryPanel;
    [SerializeField] private float delayBeforeEnd = 2f;

    private bool _escaped = false;


    public void TryEscape()
    {
        if (_escaped) return;

        int currentStage = WallProgression.GetWallStage(wallId);

        if (currentStage >= requiredStage)
        {
            TriggerWin();
        }
        else
        {
            
        }
    }

    private void TriggerWin()
    {
        _escaped = true;
        Debug.Log("œŒ¡≈√ ”ƒ¿À—ﬂ!");

        GameState.Instance.SetFlag("game_won");

        //if (victoryPanel != null) victoryPanel.SetActive(true);

        Invoke(nameof(LoadMainMenu), delayBeforeEnd);
    }

    private void LoadMainMenu()
    {
        //SaveManager.Instance.SaveCurrent();
        SceneManager.LoadScene(mainMenuScene);
    }
}