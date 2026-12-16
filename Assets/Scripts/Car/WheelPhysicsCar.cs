using UnityEngine;

[System.Serializable]
public struct WheelSetup
{
    public WheelCollider collider;
    public Transform visualMesh;
    public bool motor;
    public bool steering;
}

public class WheelPhysicsCar : MonoBehaviour
{
    [Header("Ruedas")]
    [SerializeField] private WheelSetup[] wheels;

    [Header("Físicas")]
    [SerializeField] private float motorTorque = 1200f;
    [SerializeField] private float brakeTorque = 2500f;
    [SerializeField] private float maxSteerAngle = 28f;
    [SerializeField] private Transform centerOfMass;

    private Rigidbody rb;
    private float throttleInput;
    private float steerInput;
    private bool isBraking;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (centerOfMass != null)
        {
            rb.centerOfMass = centerOfMass.localPosition;
        }
    }

    void Update()
    {
        throttleInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
        isBraking = Input.GetKey(KeyCode.Space);

        UpdateWheelVisuals();
    }

    void FixedUpdate()
    {
        foreach (WheelSetup wheel in wheels)
        {
            if (wheel.collider == null) continue;

            // Dirección (ruedas delanteras)
            if (wheel.steering)
            {
                wheel.collider.steerAngle = steerInput * maxSteerAngle;
            }

            // Tracción y frenado
            if (isBraking)
            {
                wheel.collider.motorTorque = 0f;
                wheel.collider.brakeTorque = brakeTorque;
            }
            else
            {
                wheel.collider.brakeTorque = 0f;
                wheel.collider.motorTorque = wheel.motor ? throttleInput * motorTorque : 0f;
            }
        }
    }

    private void UpdateWheelVisuals()
    {
        foreach (WheelSetup wheel in wheels)
        {
            if (wheel.collider == null || wheel.visualMesh == null) continue;

            wheel.collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            wheel.visualMesh.position = pos;
            wheel.visualMesh.rotation = rot;
        }
    }
}