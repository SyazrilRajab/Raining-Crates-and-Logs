using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameStateMachine stateMachine;
    private bool isGameOver = false;
    private bool isPaused = false;
    private int currentDifficulty;

    void Start()
    {
        stateMachine = new GameStateMachine();

        // Start at Menu
        stateMachine.SetState(new MenuState());
    }

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStartWithDifficulty += StartGame;
        GameEvents.OnPlayerDied += GameOver;
        GameEvents.OnRestart += RestartGame;
        GameEvents.OnPauseRequest += PauseGame;
        GameEvents.OnResumeRequest += ResumeGame;
        GameEvents.OnPauseToggleRequest += TogglePause;
    }

    void OnDisable()
    {
        GameEvents.OnGameStartWithDifficulty -= StartGame;
        GameEvents.OnPlayerDied -= GameOver;
        GameEvents.OnRestart -= RestartGame;
    }

    void StartGame(int difficulty)
    {
        Debug.Log("Timescale: " + Time.timeScale);
        Time.timeScale = 1f;
        Debug.Log("StartGame called");
        currentDifficulty = difficulty;
        stateMachine.SetState(new PlayingState(difficulty));
        GameEvents.OnGameStart?.Invoke();
    }

    void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        Debug.Log("GameOver called ONCE");
        stateMachine.SetState(new GameOverState());
        GameEvents.OnGameOver?.Invoke();
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false; // 👈 reset guard
        isPaused = false;
        Debug.Log("RestartGame called");
        stateMachine.SetState(new MenuState());
    }
    void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;
        stateMachine.SetState(new PauseState());
        GameEvents.OnPaused?.Invoke();
    }

    void ResumeGame()
    {
        Debug.Log("Timescale: " + Time.timeScale);
        if (!isPaused) return;

        isPaused = false;
        stateMachine.SetState(new PlayingState(currentDifficulty));
        GameEvents.OnResumed?.Invoke();
    }
    void TogglePause()
    {
        if (isGameOver) return;

        if (!isPaused)
            PauseGame();
        else
            ResumeGame();
    }
}