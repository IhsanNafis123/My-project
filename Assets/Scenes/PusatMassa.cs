using UnityEngine;

public class PusatMassa : MonoBehaviour
{
    public Rigidbody rbMobil;
    public Transform posisiTitikBerat;

    void Start()
    {
        // Menyuruh Rigidbody untuk memindahkan titik beratnya ke posisi objek baru kita
        rbMobil.centerOfMass = posisiTitikBerat.localPosition;
    }
}