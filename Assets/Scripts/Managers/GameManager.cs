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
        GameEvents.OnQuitRequested += QuitGame;
    }

    void OnDisable()
    {
        GameEvents.OnGameStartWithDifficulty -= StartGame;
        GameEvents.OnPlayerDied -= GameOver;
        GameEvents.OnRestart -= RestartGame;
        GameEvents.OnPauseRequest -= PauseGame;
        GameEvents.OnResumeRequest -= ResumeGame;
        GameEvents.OnPauseToggleRequest -= TogglePause;
        GameEvents.OnQuitRequested -= QuitGame;
    }

    void StartGame(int difficulty)
    {
        Time.timeScale = 1f;
        currentDifficulty = difficulty;
        stateMachine.SetState(new PlayingState(difficulty));
        GameEvents.OnGameStart?.Invoke();
    }

    void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        stateMachine.SetState(new GameOverState());
        GameEvents.OnGameOver?.Invoke();
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false; // 👈 reset guard
        isPaused = false;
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
    private void QuitGame()
    {
        Debug.Log("Quit pressed");
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}