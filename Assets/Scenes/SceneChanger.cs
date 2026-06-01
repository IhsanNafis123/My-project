using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneBoard : MonoBehaviour
{
    public string nextScene;
    private bool playerNear;

    void Update()
    {
        // Jika player dekat dan menekan tombol E
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    // Saat player masuk area trigger
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Tekan E untuk pindah scene");
        }
    }

    // Saat player keluar area trigger
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}