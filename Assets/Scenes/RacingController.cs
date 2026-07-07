using UnityEngine;

public class RacingController : MonoBehaviour
{
    private float horizontalInput, verticalInput;
    private float currentSteerAngle;
    private bool isBreaking;

    // UI Mobile
    private bool isGas, isRem, isKanan, isKiri;

    [Header("Pengaturan Kendaraan")]
    public float motorForce = 1500f;
    public float breakForce = 3000f;
    public float maxSteerAngle = 30f;

    [Header("Referensi Komponen")]
    public WheelCollider frontLeftWheelCollider, frontRightWheelCollider, rearLeftWheelCollider, rearRightWheelCollider;
    public Transform frontLeftWheelTransform, frontRightWheelTransform, rearLeftWheelTransform, rearRightWheelTransform;

    private void FixedUpdate()
    {
        // PENCEGAH MENCURI START: Kata "Racing" di sini sudah diganti menjadi "Balapan"
        if (RaceManager.instance != null && RaceManager.instance.currentState != RaceManager.GameState.Balapan)
        {
            ApplyBraking(breakForce); 
            UpdateWheels();
            return; 
        }

        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }

    private void GetInput()
    {
        horizontalInput = (isKanan ? 1f : 0f) + (isKiri ? -1f : 0f) + Input.GetAxis("Horizontal");
        verticalInput = (isGas ? 1f : 0f) + Input.GetAxis("Vertical");
        isBreaking = isRem || Input.GetKey(KeyCode.Space);
    }

    private void HandleMotor()
    {
        frontLeftWheelCollider.motorTorque = verticalInput * motorForce;
        frontRightWheelCollider.motorTorque = verticalInput * motorForce;
        ApplyBraking(isBreaking ? breakForce : 0f);
    }

    private void ApplyBraking(float force)
    {
        frontRightWheelCollider.brakeTorque = force;
        frontLeftWheelCollider.brakeTorque = force;
        rearLeftWheelCollider.brakeTorque = force;
        rearRightWheelCollider.brakeTorque = force;
    }

    private void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;
        frontLeftWheelCollider.steerAngle = currentSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;
    }

    private void UpdateWheels()
    {
        UpdateSingleWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateSingleWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateSingleWheel(rearRightWheelCollider, rearRightWheelTransform);
        UpdateSingleWheel(rearLeftWheelCollider, rearLeftWheelTransform);
    }

    private void UpdateSingleWheel(WheelCollider wc, Transform wt)
    {
        Vector3 pos; Quaternion rot;
        wc.GetWorldPose(out pos, out rot);
        wt.rotation = rot;
        wt.position = pos;
    }

    // Fungsi Event Trigger UI
    public void TekanGas(bool b) { isGas = b; }
    public void TekanRem(bool b) { isRem = b; }
    public void TekanKanan(bool b) { isKanan = b; }
    public void TekanKiri(bool b) { isKiri = b; }
}