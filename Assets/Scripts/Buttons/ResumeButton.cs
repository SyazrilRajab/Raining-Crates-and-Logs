using UnityEngine;
using UnityEngine.UI;

public class ResumeButton : MonoBehaviour
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Resume);
    }

    void Resume()
    {
        GameEvents.OnResumeRequest?.Invoke();
    }
}