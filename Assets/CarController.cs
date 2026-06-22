using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Car Settings")]
    public float motorForce = 700f;
    public float steerAngle = 30f;
    public float brakeForce = 3000f;
    public float maxSpeed = 50f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -1f, 0);
    }

    void FixedUpdate()
    {
        float move;
        float steer;
        bool brake;

#if UNITY_ANDROID || UNITY_IOS
        // MOBILE
        move = MobileCarInput.moveInput;
        steer = MobileCarInput.steerInput;
        brake = MobileCarInput.brakeInput;
#else
        // PC
        move = Input.GetAxis("Vertical");
        steer = Input.GetAxis("Horizontal");
        brake = Input.GetKey(KeyCode.Space);
#endif

        // GAS
        rearLeftWheel.motorTorque = move * motorForce;
        rearRightWheel.motorTorque = move * motorForce;

        // BELOK
        frontLeftWheel.steerAngle = steer * steerAngle;
        frontRightWheel.steerAngle = steer * steerAngle;

        // REM
        float currentBrake = brake ? brakeForce : 0f;

        frontLeftWheel.brakeTorque = currentBrake;
        frontRightWheel.brakeTorque = currentBrake;
        rearLeftWheel.brakeTorque = currentBrake;
        rearRightWheel.brakeTorque = currentBrake;

        // BATAS KECEPATAN
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * maxSpeed;
        }
    }
}