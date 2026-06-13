using UnityEngine;

public class Fire : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManagement.Instance.InfoZone.ShowTextInfoUI("Le feu ça brule, attention");

        }

    }
}
