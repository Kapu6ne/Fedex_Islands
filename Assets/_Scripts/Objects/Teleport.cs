using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Scene islandsScene = SceneManager.GetSceneByName("Islands");
        Scene lastIslandsScene = SceneManager.GetSceneByName("LastIsland");          

        if (other.tag == "Player")
        {            
            // On vérifie la scène chargée pour pouvoir charger l'autre
            if (islandsScene.isLoaded)
            {                
                SceneManager.UnloadSceneAsync("Islands");
                SceneManager.LoadScene("LastIsland", LoadSceneMode.Additive);                
            }
            else if (lastIslandsScene.isLoaded)
            {
                SceneManager.UnloadSceneAsync("LastIsland");
                SceneManager.LoadScene("Islands", LoadSceneMode.Additive);                  
            }
            
        }
    }
}
