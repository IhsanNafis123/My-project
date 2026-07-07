    using UnityEngine;
    using TMPro;
    using UnityEngine.SceneManagement;
    using System.Collections;
    using UnityEngine.AI; // Wajib untuk NavMesh (Ghost AI)

    public class RaceManager : MonoBehaviour
    {
        public static RaceManager instance;

        public enum GameState { Menunggu, HitungMundur, Balapan, Selesai }
        public GameState currentState = GameState.Menunggu;

        [Header("Panel UI")]
        public GameObject panelInfoCaraBermain;
        public GameObject panelHasilAkhir;

        [Header("Teks UI")]
        public TextMeshProUGUI teksHitungMundur;
        public TextMeshProUGUI teksWaktuTimer;
        public TextMeshProUGUI teksHasilWaktu;

        [Header("Pengaturan Mobil Ghost (Opsional)")]
        public NavMeshAgent ghostAI;
        public Transform garisFinish;

        private float waktuMulai;

        void Awake()
        {
            if (instance == null) instance = this;
        }

        void Start()
        {
            panelInfoCaraBermain.SetActive(true);
            panelHasilAkhir.SetActive(false);
            teksHitungMundur.text = "";
            teksWaktuTimer.text = "00:00.00";
            currentState = GameState.Menunggu;

            // Tahan mobil Ghost agar tidak jalan duluan
            if (ghostAI != null) ghostAI.isStopped = true;
        }

        public void MulaiBalapan()
        {
            panelInfoCaraBermain.SetActive(false);
            StartCoroutine(ProsesHitungMundur());
        }

        IEnumerator ProsesHitungMundur()
        {
            currentState = GameState.HitungMundur;
            
            for (int i = 3; i > 0; i--)
            {
                teksHitungMundur.text = i.ToString();
                yield return new WaitForSeconds(1f);
            }
            
            teksHitungMundur.text = "GO!";
            waktuMulai = Time.time;
            currentState = GameState.Balapan; 
            
            // --- MOBIL GHOST MULAI JALAN DI SINI ---
            if (ghostAI != null && garisFinish != null) {
                ghostAI.isStopped = false;
                ghostAI.SetDestination(garisFinish.position);
            }
            
            yield return new WaitForSeconds(1f);
            teksHitungMundur.text = "";
        }

        void Update()
        {
            // Timer HANYA jalan kalau statusnya "Balapan"
            if (currentState == GameState.Balapan)
            {
                float t = Time.time - waktuMulai;
                teksWaktuTimer.text = string.Format("{0:00}:{1:00}.{2:00}", (int)t / 60, (int)t % 60, (int)(t * 100) % 100);
            }
        }

        public void SentuhGarisFinish()
        {
            if (currentState == GameState.Balapan)
            {
                currentState = GameState.Selesai; 
                panelHasilAkhir.SetActive(true);
                teksHasilWaktu.text = "Catatan Waktu: " + teksWaktuTimer.text;

                // Hentikan mobil Ghost jika kita sudah menang
                if (ghostAI != null) ghostAI.isStopped = true;
            }
        }

        public void UlangiLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
        public void KeluarKeMenu() { Debug.Log("Keluar ditekan!"); }
    }