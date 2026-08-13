using System;

public static class GameEvents
{
    public static Action OnGameStart;
    public static Action<int> OnGameStartWithDifficulty;
    public static Action OnPlayerDied;
    public static Action OnGameOver;
    public static Action OnRestart; 
    public static System.Action<int> OnScoreAdd;
    public static Action OnPlayerHit;
    public static Action OnExplosion;
    public static Action OnPauseRequest;
    public static Action OnPauseToggleRequest;
    public static Action OnResumeRequest;
    public static Action OnPaused;
    public static Action OnResumed;
    public static Action<int> OnHealthChanged;
    public static Action<int> OnWaveChanged;
    public static Action OnFreezeObstacles;
    public static Action OnUnfreezeObstacles;
    public static Action<float> OnDashUsed;
    public static Action OnDashReady;
    public static Action OnDoubleScoreCollected;
    public static System.Action<int> OnScoreMultiplierChanged;
    public static Action OnUpgradePhaseStart;
    public static Action OnUpgradePhaseEnd;
    public static Action OnUpgradeMenuOpened;
    public static Action OnUpgradeMenuClosed;
    public static Action OnQuitRequested;
}

