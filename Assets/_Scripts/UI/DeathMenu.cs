using TMPro;
using UnityEngine;

public class DeathMenu : MonoBehaviour
{

    [SerializeField] private GameObject _deathScreen;
    [SerializeField] private TextMeshProUGUI _deathText;

    private void Start()
    {
        _deathScreen.SetActive(false);
    }

    public void OpenDeathScreen(string text)
    {
        UIManagement.Instance.CloseAllUI();

        _deathScreen.SetActive(true);
        _deathText.text = text;

        foreach (var action in ReadInputs.Instance.PlayerInput.actions)
        {
            if (action.name != "Zoom" || (action.name != "Look") ||(action.name != "RightClick"))
            {
                action.Disable();
            }
        }
    }
}
