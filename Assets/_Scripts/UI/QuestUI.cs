using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    [SerializeField] private GameObject _questContainer;
    [SerializeField] private GameObject _questInfoContainer;
    [SerializeField] private TextMeshProUGUI _questTitle;
    [SerializeField] private TextMeshProUGUI _questContent;
    [SerializeField] private TextMeshProUGUI _questInfoTitle;
    [SerializeField] private TextMeshProUGUI _questInfoContent;
    [SerializeField] private Image _questInfoContentImage;


    public void ShowTitleQuestUI(string textToShow)
    {
        _questContainer.SetActive(true);
        _questTitle.text = textToShow;
    }

    public void ShowTextQuestUI(string textToShow)
    {
        _questContainer.SetActive(true);
        _questContent.text = textToShow;
    }

    public void CloseQuestUI()
    {
        _questTitle.text = "";
        _questContent.text = "";
        _questContainer.SetActive(false);
    }

    public void OpenQuestInfo(string title, string content)
    {
        _questInfoContainer.SetActive(true);
        _questInfoContentImage.color = Color.gray5;
        _questInfoTitle.text = title;
        _questInfoContent.text = content;
    }

    public void QuestInfoSuccess()
    {
        _questInfoContentImage.color = Color.green;
    }

    public void CloseQuestInfo()
    {
        Color myColor;
        ColorUtility.TryParseHtmlString("#666A65", out myColor);
        _questInfoContentImage.color = myColor;
        _questInfoTitle.text = "";
        _questInfoContent.text = "";
        _questInfoContainer.SetActive(false);
    }

}
