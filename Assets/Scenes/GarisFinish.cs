using UnityEngine;

public class GarisFinish : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Pastikan mobil player memiliki tag "Player"
        if (other.CompareTag("Player") || other.transform.IsChildOf(other.transform.root))
        {
            if (RaceManager.instance != null)
            {
                RaceManager.instance.SentuhGarisFinish();
            }
        }
    }
}