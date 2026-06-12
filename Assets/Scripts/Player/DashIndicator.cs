using TMPro;
using UnityEngine;

public class DashIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dashText;

    void OnEnable()
    {
        GameEvents.OnDashUsed += DashUsed;
        GameEvents.OnDashReady += DashReady;
    }

    void OnDisable()
    {
        GameEvents.OnDashUsed -= DashUsed;
        GameEvents.OnDashReady -= DashReady;
    }

    void Start()
    {
        DashReady();
    }

    void DashUsed(float cooldown)
    {
        Color c = dashText.color;
        c.a = 0.25f;
        dashText.color = c;
    }

    void DashReady()
    {
        Color c = dashText.color;
        c.a = 1f;
        dashText.color = c;
    }
}