using UnityEngine;

public class cameraRacing : MonoBehaviour
{
    [Header("Target yang Diikuti")]
    public Transform target; // Kolom untuk memasukkan objek mobil

    [Header("Pengaturan Posisi Kamera")]
    public float jarakBelakang = 6.0f; // Jarak kamera di belakang mobil
    public float tinggiKamera = 3.0f;  // Tinggi kamera dari tanah

    [Header("Pengaturan Kehalusan")]
    public float kecepatanGerak = 10.0f;
    public float kecepatanPutar = 10.0f;

    // Menggunakan LateUpdate agar kamera bergerak SETELAH mobil selesai bergerak (mencegah patah-patah/jitter)
    void LateUpdate()
    {
        if (target == null) return; // Jika target kosong, jangan lakukan apa-apa

        // 1. Tentukan posisi yang seharusnya dituju kamera (di belakang dan di atas mobil)
        Vector3 posisiTarget = target.position - (target.forward * jarakBelakang) + (Vector3.up * tinggiKamera);

        // 2. Gerakkan kamera ke posisi tersebut secara perlahan (Smooth)
        transform.position = Vector3.Lerp(transform.position, posisiTarget, kecepatanGerak * Time.deltaTime);

        // 3. Tentukan arah rotasi agar kamera selalu melihat ke arah mobil
        Quaternion rotasiTarget = Quaternion.LookRotation(target.position - transform.position);

        // 4. Putar kamera ke arah tersebut secara perlahan (Smooth)
        transform.rotation = Quaternion.Slerp(transform.rotation, rotasiTarget, kecepatanPutar * Time.deltaTime);
    }
}