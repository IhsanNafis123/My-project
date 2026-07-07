using UnityEngine;

public class InfoPanelManager : MonoBehaviour
{
    public GameObject panelInfo; 

    void Start()
    {
        // Langsung munculkan panel setiap kali game/scene baru dimulai
        panelInfo.SetActive(true); 
        
        // Pause game sementara agar pemain bisa membaca
        Time.timeScale = 0f;       
    }

    public void TutupPanel()
    {
        // Sembunyikan panel (dan tombol di dalamnya)
        panelInfo.SetActive(false);    
        
        // Jalankan waktu game kembali
        Time.timeScale = 1f;           
    }
}