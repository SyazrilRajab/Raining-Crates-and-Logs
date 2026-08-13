using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public void QuitGame()
    {
        GameEvents.OnQuitRequested?.Invoke();
    }
}