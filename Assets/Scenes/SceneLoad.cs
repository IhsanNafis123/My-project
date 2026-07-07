using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public void LoadSceneBaru(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void KembaliKeLobby()
    {
        // Ganti "Lobby" dengan nama scene menu utama Anda
        SceneManager.LoadScene("Main Menu"); 
    }
    public void KeluarGame()
    {
        Debug.Log("Aplikasi keluar");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}