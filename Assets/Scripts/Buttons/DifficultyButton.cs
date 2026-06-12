using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    private Button button;
    private GameManager gameManager;

    public int difficulty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(SetDifficulty);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SetDifficulty()
    {
        Debug.Log("Difficulty selected: " + difficulty);

        GameEvents.OnGameStart?.Invoke();                 // 👈 UI, player, score
        GameEvents.OnGameStartWithDifficulty?.Invoke(difficulty); // 👈 spawning
    }
}
