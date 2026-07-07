using UnityEngine;
using TMPro;
using UnityEngine.AI;
using System.Collections;

public class RaceController : MonoBehaviour
{
    public NavMeshAgent ghostAI;
    public Transform garisFinish;
    public TextMeshProUGUI uiText; // Teks untuk 123 GO
    public TextMeshProUGUI timerText; // Teks khusus Timer
    
    private float startTime;
    private bool isRacing = false;

    void Start() {
        if (ghostAI != null) ghostAI.isStopped = true;
        uiText.text = "";
        timerText.text = "00:00.00";
        StartCoroutine(RaceSequence());
    }

    IEnumerator RaceSequence() {
        for (int i = 3; i > 0; i--) {
            uiText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }
        uiText.text = "GO!";
        
        startTime = Time.time; // Mulai hitung waktu
        isRacing = true;
        
        if (ghostAI != null) {
            ghostAI.isStopped = false;
            ghostAI.SetDestination(garisFinish.position);
        }
        
        yield return new WaitForSeconds(1f);
        uiText.text = "";
    }

    void Update() {
        if (isRacing) {
            float t = Time.time - startTime;
            timerText.text = string.Format("{0:00}:{1:00}.{2:00}", (int)t / 60, (int)t % 60, (int)(t * 100) % 100);
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player") || other.transform.IsChildOf(other.transform.root)) {
            isRacing = false;
            uiText.text = "FINISH!";
            if (ghostAI != null) ghostAI.isStopped = true;
        }
    }
}