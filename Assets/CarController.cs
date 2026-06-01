using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    // DEPAN
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;

    // BELAKANG
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Car Settings")]
    public float normalSpeed = 500f;
    public float turboSpeed = 1200f;
    public float steerAngle = 25f;
    public float brakeForce = 2500f;
    public float maxSpeed = 45f;

    [Header("NOS Settings")]
    public float nosForce = 1500f;
    public KeyCode nosKey = KeyCode.LeftShift;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Stabil kendaraan
        rb.centerOfMass = new Vector3(0, -1f, 0);
    }

    void FixedUpdate()
    {
        // INPUT
        float move = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");

        // SPEED NORMAL
        float currentSpeed = normalSpeed;

        // =========================
        // NOS / TURBO
        // =========================
        if (Input.GetKey(nosKey))
        {
            currentSpeed = turboSpeed;

            // DORONGAN NOS
            rb.AddForce(transform.forward * nosForce);
        }

        // =========================
        // GERAK MOBIL
        // =========================
        rearLeftWheel.motorTorque = move * currentSpeed;
        rearRightWheel.motorTorque = move * currentSpeed;

        // =========================
        // BELOK
        // =========================
        frontLeftWheel.steerAngle = steer * steerAngle;
        frontRightWheel.steerAngle = steer * steerAngle;

        // =========================
        // REM
        // =========================
        if (Input.GetKey(KeyCode.Space))
        {
            rearLeftWheel.brakeTorque = brakeForce;
            rearRightWheel.brakeTorque = brakeForce;
        }
        else
        {
            rearLeftWheel.brakeTorque = 0;
            rearRightWheel.brakeTorque = 0;
        }

        // =========================
        // BATAS KECEPATAN
        // =========================
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * maxSpeed;
        }
    }
}