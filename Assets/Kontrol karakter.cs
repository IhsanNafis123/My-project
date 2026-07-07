using UnityEngine;

public class KontrolKarakter : MonoBehaviour
{
    public float kecepatanJalan = 10f;
    public float kecepatanBelok = 50f;

    // Status tombol apakah sedang ditahan atau tidak
    private bool isMaju = false;
    private bool isMundur = false;
    private bool isKanan = false;
    private bool isKiri = false;

    void Update()
    {
        // Mengeksekusi pergerakan setiap frame jika statusnya true (ditahan)
        if (isMaju) transform.Translate(Vector3.forward * kecepatanJalan * Time.deltaTime);
        if (isMundur) transform.Translate(Vector3.back * kecepatanJalan * Time.deltaTime);
        if (isKanan) transform.Rotate(Vector3.up * kecepatanBelok * Time.deltaTime);
        if (isKiri) transform.Rotate(Vector3.down * kecepatanBelok * Time.deltaTime);
    }

    // --- FUNGSI UNTUK DIPANGGIL OLEH TOMBOL UI ---
    
    public void TekanGas(bool ditahan)
    {
        isMaju = ditahan;
    }

    public void TekanRem(bool ditahan)
    {
        isMundur = ditahan;
    }

    public void TekanKanan(bool ditahan)
    {
        isKanan = ditahan;
    }

    public void TekanKiri(bool ditahan)
    {
        isKiri = ditahan;
    }
}