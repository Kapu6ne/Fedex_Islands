using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _optionsPanel;
    [SerializeField] private GameObject _pauseMenu;
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _ambiantSlider;
    [SerializeField] private Slider _sfxSlider;

    [SerializeField] private string _masterVolumeParameter = "MasterVolume";
    [SerializeField] private string _musicVolumeParameter = "MusicVolume";
    [SerializeField] private string _ambiantVolumeParameter = "AmbiantVolume";
    [SerializeField] private string _sfxVolumeParameter = "SFXVolume";

    private void Start()
    {
        _optionsPanel.SetActive(false);
        _pauseMenu.SetActive(false);

        _masterSlider.onValueChanged.AddListener(onValueChangedMasterVolume);
        _musicSlider.onValueChanged.AddListener(onValueChangedMusicVolume);
        _ambiantSlider.onValueChanged.AddListener(onValueChangedAmbiantVolume);
        _sfxSlider.onValueChanged.AddListener(onValueChangedSFXVolume); 

        _masterSlider.value = GetVolume(_masterVolumeParameter);
        _musicSlider.value = GetVolume(_musicVolumeParameter);
        _ambiantSlider.value = GetVolume(_ambiantVolumeParameter);
        _sfxSlider.value = GetVolume(_sfxVolumeParameter);
    }


    public void PauseGame()
    {
        Time.timeScale = 0f;
        UIManagement.Instance.CloseAllUI();        
        _pauseMenu.SetActive(true);
        ReadInputs.Instance.DisableInputs(new string[] { "Pause" });
    }

    public void ResumeGame()
    {        
        Time.timeScale = 1f;
        _optionsPanel.SetActive(false);
        _pauseMenu.SetActive(false);
        UIManagement.Instance.InventoryUI.OpenWeaponsBar();
        UIManagement.Instance.LifeBar.OpenLifeBar();
        ReadInputs.Instance.EnableInputs();
    }

    public void OnClickOptions()
    {
        _optionsPanel.SetActive(true);
    }

    public void OnClickCloseOptions()
    {
        _optionsPanel.SetActive(false);
    }

    public void OnClickMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameMenu", LoadSceneMode.Single);
    }

    public void OnClickResume()
    {
        ReadInputs.Instance.pauseGame = false;
        ResumeGame();
    }

    private float GetVolume(string parameter)
    {
        float currentVolume;
        _audioMixer.GetFloat(parameter, out currentVolume);
        return Mathf.Pow(10, currentVolume / 20);
    }

    private void SetVolume(string parameter, float sliderValue)
    {
        float volumeInDB = Mathf.Log10(Mathf.Max(sliderValue, 0.0001f)) * 20; // Évite Log10(0)
        _audioMixer.SetFloat(parameter, volumeInDB);
    }

    public void onValueChangedMasterVolume(float value)
    {
        SetVolume(_masterVolumeParameter, value);
    }

    public void onValueChangedMusicVolume(float value)
    {
        SetVolume(_musicVolumeParameter, value);
    }
    public void onValueChangedAmbiantVolume(float value)
    {
        SetVolume(_ambiantVolumeParameter, value);
    }

    public void onValueChangedSFXVolume(float value)
    {
        SetVolume(_sfxVolumeParameter, value);

    }
}
