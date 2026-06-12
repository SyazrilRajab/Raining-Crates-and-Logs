using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(RequestToggle);
    }

    void RequestToggle()
    {
        GameEvents.OnPauseToggleRequest?.Invoke();
    }
}