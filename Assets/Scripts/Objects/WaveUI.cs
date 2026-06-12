using TMPro;
using UnityEngine;

public class WaveUI : MonoBehaviour
{
    private TextMeshProUGUI waveText;

    void Awake()
    {
        waveText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        GameEvents.OnWaveChanged += UpdateWaveText;
        GameEvents.OnRestart += ResetWaveUI;
    }

    void OnDisable()
    {
        GameEvents.OnWaveChanged -= UpdateWaveText;
        GameEvents.OnRestart -= ResetWaveUI;
    }

    void UpdateWaveText(int wave)
    {
        waveText.text = "Wave: " + wave;
    }

    void ResetWaveUI()
    {
        waveText.text = "";
    }
}