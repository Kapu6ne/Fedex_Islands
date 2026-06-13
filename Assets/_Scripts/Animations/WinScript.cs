using UnityEngine;
using UnityEngine.Playables;

public class WinScript : MonoBehaviour
{

    [SerializeField] private PlayableDirector _playableDirector;
    [SerializeField] private Camera _cameraAnimation;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ReadInputs.Instance.DisableAllInputs();
            _cameraAnimation.depth = 1;
            _playableDirector.Play();
        }
        
    }

    public void endGame()
    {
        UIManagement.Instance.DeathMenu.OpenDeathScreen("Bravo !!!\nVous êtes enfin à la maison");
        
    }
}
