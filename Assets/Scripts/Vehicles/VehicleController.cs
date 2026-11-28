using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Settings (Section 5)")]
    [SerializeField] private float motorForce = 1800f;
    [SerializeField] private float brakeForce = 3000f;
    [SerializeField] private float maxSteerAngle = 32f;
    [SerializeField] private float maxSpeed = 28f; // ~100 km/h
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0f);

    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeftWheel;
    [SerializeField] private WheelCollider frontRightWheel;
    [SerializeField] private WheelCollider rearLeftWheel;
    [SerializeField] private WheelCollider rearRightWheel;

    [Header("Seats")]
    [SerializeField] private Transform driverSeat;
    [SerializeField] private Transform exitPoint;

    private Rigidbody rb;
    private PlayerController currentDriver;
    private float throttleInput;
    private float steerInput;
    private bool isBraking;

    public bool HasDriver => currentDriver != null;
    public float CurrentSpeedKmh => rb != null ? rb.velocity.magnitude * 3.6f : 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;
    }

    private void FixedUpdate()
    {
        if (!HasDriver)
        {
            ApplyBrakes(brakeForce);
            return;
        }

        HandleMotor();
        HandleSteering();
    }

    private void HandleMotor()
    {
        float currentSpeed = rb.velocity.magnitude;
        float appliedMotor = (currentSpeed < maxSpeed) ? throttleInput * motorForce : 0f;

        if (rearLeftWheel != null) rearLeftWheel.motorTorque = appliedMotor;
        if (rearRightWheel != null) rearRightWheel.motorTorque = appliedMotor;

        ApplyBrakes(isBraking ? brakeForce : 0f);
    }

    private void HandleSteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        if (frontLeftWheel != null) frontLeftWheel.steerAngle = steerAngle;
        if (frontRightWheel != null) frontRightWheel.steerAngle = steerAngle;
    }

    private void ApplyBrakes(float force)
    {
        if (frontLeftWheel != null) frontLeftWheel.brakeTorque = force;
        if (frontRightWheel != null) frontRightWheel.brakeTorque = force;
        if (rearLeftWheel != null) rearLeftWheel.brakeTorque = force;
        if (rearRightWheel != null) rearRightWheel.brakeTorque = force;
    }

    public void SetDriveInput(float throttle, float steer, bool brake)
    {
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
        isBraking = brake;
    }

    public bool EnterVehicle(PlayerController player)
    {
        if (HasDriver || player == null)
            return false;

        currentDriver = player;
        player.enabled = false;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.transform.SetParent(driverSeat != null ? driverSeat : transform);
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.identity;

        Debug.Log("JUTRAX : Joueur installé dans le véhicule " + gameObject.name);
        return true;
    }

    public void ExitVehicle()
    {
        if (!HasDriver)
            return;

        PlayerController player = currentDriver;
        currentDriver = null;
        throttleInput = 0f;
        steerInput = 0f;

        player.transform.SetParent(null);
        player.transform.position = exitPoint != null
            ? exitPoint.position
            : transform.position + transform.right * -2.2f + Vector3.up * 0.5f;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = true;

        player.enabled = true;
        Debug.Log("JUTRAX : Joueur sorti du véhicule.");
    }
}
