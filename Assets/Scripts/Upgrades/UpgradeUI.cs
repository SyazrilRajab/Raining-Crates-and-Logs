using System.Collections.Generic;
using UnityEngine;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject panel;
    [SerializeField] private UpgradeButton buttonPrefab;
    [SerializeField] private Transform buttonParent;
    [SerializeField] private WaveManager waveManager;

    private readonly List<UpgradeButton> spawnedButtons = new();

    private PlayerController currentPlayer;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }
    void OnEnable()
    {
        GameEvents.OnUpgradePhaseStart += OpenUpgradeMenu;
    }

    void OnDisable()
    {
        GameEvents.OnUpgradePhaseStart -= OpenUpgradeMenu;
    }
    private void OpenUpgradeMenu()
    {
        Show();
    }
    public void Show()
    {
        currentPlayer = player;
        ClearButtons();

        List<UpgradeData> choices = UpgradeManager.Instance.GetUpgradeChoices(3);

        foreach (UpgradeData choice in choices)
        {
            UpgradeButton button = Instantiate(buttonPrefab, buttonParent);

            button.Setup(choice);

            spawnedButtons.Add(button);
        }
        panel.SetActive(true);
        GameEvents.OnUpgradeMenuOpened?.Invoke();
        Time.timeScale = 0f;
    }

    public void SelectUpgrade(UpgradeData data)
    {
        currentPlayer.ApplyUpgrade(data);
        panel.SetActive(false);
        GameEvents.OnUpgradeMenuClosed?.Invoke();
        ClearButtons();
        Time.timeScale = 1f;
        waveManager.ContinueToNextWave();
    }
    private void ClearButtons()
    {
        foreach (UpgradeButton button in spawnedButtons)
        {
            Destroy(button.gameObject);
        }

        spawnedButtons.Clear();
    }
}