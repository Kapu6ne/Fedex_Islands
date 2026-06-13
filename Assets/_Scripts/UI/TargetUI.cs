using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TargetUI : MonoBehaviour
{
    [SerializeField] private GameObject _target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _target.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        _target.SetActive(ReadInputs.Instance.target);


    }

    public void CloseTarget()
    {
        ReadInputs.Instance.target = false;
    }

}
