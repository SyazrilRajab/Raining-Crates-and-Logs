using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button button;

    private UpgradeData upgrade;

    public void Setup(UpgradeData data)
    {
        upgrade = data;

        titleText.text = data.upgradeName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnPressed);
    }

    void OnPressed()
    {
        UpgradeUI.Instance.SelectUpgrade(upgrade);
    }
}