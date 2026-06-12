using TMPro;
using UnityEngine;

public class ScoreMultiplierIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI multiplierText;

    void OnEnable()
    {
        GameEvents.OnScoreMultiplierChanged += UpdateMultiplier;
        GameEvents.OnRestart += ResetIndicator;
    }

    void OnDisable()
    {
        GameEvents.OnScoreMultiplierChanged -= UpdateMultiplier;
        GameEvents.OnRestart -= ResetIndicator;
    }

    void Start()
    {
        multiplierText.text = "";
    }

    void UpdateMultiplier(int multiplier)
    {
        Debug.Log("UI received multiplier: " + multiplier);

        if (multiplier > 1)
        {
            multiplierText.text = "Multiplier: x" + multiplier;
        }
        else
        {
            multiplierText.text = "";
        }
    }

    void ResetIndicator()
    {
        multiplierText.text = "";
    }
}