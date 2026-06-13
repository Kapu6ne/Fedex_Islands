using UnityEngine;
using UnityEngine.UI;

public class LifeBar : MonoBehaviour
{
    [SerializeField] private Image _emptyBar;
    [SerializeField] private Image _filledBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _filledBar.fillAmount = (float)PlayerInfo.Instance.life / (float)PlayerInfo.Instance.maxLife;
        _filledBar.fillAmount = Mathf.Lerp(0.2f, 1f, _filledBar.fillAmount);
    }

    public void CloseLifeBar()
    {
        _emptyBar.gameObject.SetActive(false);
        _filledBar.gameObject.SetActive(false);
    }
    public void OpenLifeBar()
    {
        _emptyBar.gameObject.SetActive(true);
        _filledBar.gameObject.SetActive(true);
    }


}
