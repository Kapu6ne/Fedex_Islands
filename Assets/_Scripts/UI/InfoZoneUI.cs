using System.Collections;
using TMPro;
using UnityEngine;

public class InfoZoneUI : MonoBehaviour
{

    [SerializeField] private GameObject _textInfoZone;
    [SerializeField] private TextMeshProUGUI _infoText;


    private void Start()
    {
        _textInfoZone.SetActive(false);
    }

    public void ShowTextInfoUI(string textToShow)
    {
        _textInfoZone.SetActive(true);
        _infoText.text = textToShow;
        StartCoroutine(AutoEraseInfoText());
    }

    public void ShowPermanentTextInfoUI(string textToShow)
    {
        _textInfoZone.SetActive(true);
        _infoText.text = textToShow;       
    }


    public void CloseTextInfoUI()
    {
        _infoText.text = "";
        _textInfoZone.SetActive(false);
    }

    public void OnClickTextInfoZone()
    {
        CloseTextInfoUI();
    }

    private IEnumerator AutoEraseInfoText()
    {
        yield return new WaitForSeconds(10);
        CloseTextInfoUI();
    }
}
