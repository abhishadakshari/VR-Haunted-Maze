using UnityEngine;

public class PlatformTiltController : MonoBehaviour
{
    public Transform leftController;
    public Transform platform;

    public float maxTiltAngle = 5f;
    public float smoothSpeed = 10f;
    public float startDelay = 1f;

    public bool enableKeyboardControl = true;
    public float keyboardTiltSpeed = 20f;

    private Quaternion initialControllerRotation;
    private Quaternion initialPlatformRotation;
    private float startTime;
    private bool initialized = false;
    
    private float keyboardTiltX = 0f;
    private float keyboardTiltZ = 0f;

    void Start()
    {
        if (platform != null)
            initialPlatformRotation = platform.rotation;

        startTime = Time.time;
    }

    void Update()
    {
        if (platform == null) return;
        if (Time.time < startTime + startDelay) return;

        if (leftController != null && !initialized)
        {
            initialControllerRotation = leftController.rotation;
            initialized = true;
        }

        float tiltX = 0f;
        float tiltZ = 0f;

        if (leftController != null && initialized)
        {
            Quaternion relativeRotation = leftController.rotation * Quaternion.Inverse(initialControllerRotation);
            Vector3 controllerUp = relativeRotation * Vector3.up;
            
            tiltX = controllerUp.x * maxTiltAngle;
            tiltZ = controllerUp.z * -maxTiltAngle;
        }

        if (enableKeyboardControl)
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Input.GetKey(KeyCode.W)) vertical -= 1f;
            if (Input.GetKey(KeyCode.S)) vertical += 1f;
            if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D)) horizontal += 1f;

            keyboardTiltX += horizontal * keyboardTiltSpeed * Time.deltaTime;
            keyboardTiltZ += vertical * keyboardTiltSpeed * Time.deltaTime;

            keyboardTiltX = Mathf.Clamp(keyboardTiltX, -maxTiltAngle, maxTiltAngle);
            keyboardTiltZ = Mathf.Clamp(keyboardTiltZ, -maxTiltAngle, maxTiltAngle);

            if (Input.GetKeyDown(KeyCode.R))
            {
                keyboardTiltX = 0f;
                keyboardTiltZ = 0f;
            }

            tiltX += keyboardTiltX;
            tiltZ += keyboardTiltZ;
        }

        tiltX = Mathf.Clamp(tiltX, -maxTiltAngle * 2, maxTiltAngle * 2); 
        tiltZ = Mathf.Clamp(tiltZ, -maxTiltAngle * 2, maxTiltAngle * 2);

        Quaternion targetRotation = initialPlatformRotation * Quaternion.Euler(tiltZ, 0, tiltX);

        platform.rotation = Quaternion.Slerp(platform.rotation, targetRotation, Time.deltaTime * smoothSpeed);
    }
}