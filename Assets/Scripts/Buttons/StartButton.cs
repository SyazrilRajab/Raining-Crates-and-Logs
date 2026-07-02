using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(StartGame);
    }

    private void StartGame()
    {
        Debug.Log("Start pressed");

        GameEvents.OnGameStartWithDifficulty?.Invoke(1);
    }
}