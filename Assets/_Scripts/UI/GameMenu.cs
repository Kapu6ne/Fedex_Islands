using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public void OnClickRunGame()
    {       
        SceneManager.LoadScene("ToolsScene", LoadSceneMode.Single);
        SceneManager.LoadScene("Islands", LoadSceneMode.Additive);
    }

    public void OnClickQuit()
    {
        Application.Quit();
    }

}
