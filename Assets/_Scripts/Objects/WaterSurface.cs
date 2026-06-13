using System.Collections;
using UnityEngine;

public class WaterSurface : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {        
        if (other.CompareTag("Player")) 
        {            
            PlayerActions _action = other.GetComponent<PlayerActions>();
            if (_action != null)
            {
                StartCoroutine(Sink(_action));
                
            }
            
        }
    }


    private IEnumerator Sink(PlayerActions action)
    {
        yield return new WaitForSeconds(1f);
        action.Die("Hélas, tu ne sais pas nager...");
    }
}
