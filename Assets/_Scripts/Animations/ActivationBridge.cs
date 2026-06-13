using UnityEngine;

public class ActivationBridge : MonoBehaviour
{
    [SerializeField] private Camera _cameraBridge;
    [SerializeField] private GameObject _audioAnimation;

    public void BeginActions()
    {
        ReadInputs.Instance.DisableAllInputs();
        _cameraBridge.depth = 2;        
        _audioAnimation.SetActive(true);

    }

    public void EndActions()
    {
        ReadInputs.Instance.EnableInputs();
        _cameraBridge.depth = -2;
        _audioAnimation.SetActive(false);
    }      


}
