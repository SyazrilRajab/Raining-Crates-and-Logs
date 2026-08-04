using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject gameOverText;
    public Button restartButton;
    public GameObject scoreText;
    public GameObject pauseText;
    public GameObject pauseButton;
    public GameObject resumeButton;
    public GameObject livesText;
    public GameObject waveText;
    public GameObject dashIndicator;
    public GameObject multiplierText;

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStart += ShowGameUI;
        GameEvents.OnGameOver += ShowGameOverUI;
        GameEvents.OnRestart += ResetUI;
        GameEvents.OnPaused += ShowPauseUI;
        GameEvents.OnResumed += HidePauseUI;
        GameEvents.OnUpgradeMenuOpened += HidePauseButton;
        GameEvents.OnUpgradeMenuClosed += ShowPauseButton;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= ShowGameUI;
        GameEvents.OnGameOver -= ShowGameOverUI;
        GameEvents.OnRestart -= ResetUI;
        GameEvents.OnPaused -= ShowPauseUI;
        GameEvents.OnResumed -= HidePauseUI;
        GameEvents.OnUpgradeMenuOpened -= HidePauseButton;
        GameEvents.OnUpgradeMenuClosed -= ShowPauseButton;
    }

    void ShowGameUI()
    {
        titleScreen.SetActive(false);
        scoreText.SetActive(true);
        pauseButton.SetActive(true);
        livesText.SetActive(true);
        waveText.SetActive(true);
        dashIndicator.SetActive(true);
        multiplierText.SetActive(true);
    }

    void ShowGameOverUI()
    {
        gameOverText.SetActive(true);
        restartButton.gameObject.SetActive(true);
        pauseButton.SetActive(false);
    }
    void ResetUI()
    {
        titleScreen.SetActive(true);
        gameOverText.SetActive(false);
        restartButton.gameObject.SetActive(false);
        scoreText.SetActive(false);
        pauseText.SetActive(false);
        pauseButton.SetActive(false);
        resumeButton.SetActive(false);
        livesText.SetActive(false); 
        waveText.SetActive(false);
        dashIndicator.SetActive(false);
        multiplierText.SetActive(false);
    }
    void ShowPauseUI()
    {
        pauseText.SetActive(true);
        pauseButton.SetActive(false);
        restartButton.gameObject.SetActive(true);
        resumeButton.SetActive(true);
    }

    void HidePauseUI()
    {
        pauseText.SetActive(false);
        pauseButton.SetActive(true);
        restartButton.gameObject.SetActive(false);
        resumeButton.SetActive(false);
    }
    void HidePauseButton()
    {
        pauseButton.SetActive(false);
    }

    void ShowPauseButton()
    {
        pauseButton.SetActive(true);
    }
}