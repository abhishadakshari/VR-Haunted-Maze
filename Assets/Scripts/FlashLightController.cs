using UnityEngine;
using UnityEngine.XR;

public class FlashlightController : MonoBehaviour
{
    public Transform rightController;
    
    public float lightRange = 30f;
    public float lightIntensity = 500f;
    public float spotAngle = 60f;
    public Color lightColor = Color.white;
    
    public float lightHeight = 15f; 
    public float lightHorizontalOffset = 5f; 
    public bool pointAtControllerAim = true;
    public float maxRayDistance = 100f;
    public float moveSpeed = 5f; 
    
    public bool canToggle = true;
    public KeyCode toggleKey = KeyCode.F;
    
    
    private Light flashlight;
    private GameObject lightObject;
    private bool flashlightOn = true;
    private bool previousButtonState = false;
    private Vector3 targetLightPosition;

    void Start()
    {
        
        lightObject = new GameObject("Flashlight");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = Vector3.zero;
        lightObject.transform.localRotation = Quaternion.identity;
        
        flashlight = lightObject.AddComponent<Light>();
        flashlight.type = LightType.Spot;
        flashlight.range = lightRange;
        flashlight.intensity = lightIntensity;
        flashlight.spotAngle = spotAngle;
        flashlight.color = lightColor;
        flashlight.shadows = LightShadows.Soft;
        flashlight.enabled = flashlightOn;
        
        targetLightPosition = new Vector3(0, lightHeight, 0);
        
    }

    void Update()
    {
        if (flashlight == null) return;

        HandleToggleInput();

        
        if (pointAtControllerAim && rightController != null)
        {
            RaycastHit hit;
            Vector3 targetPoint;
            
            if (Physics.Raycast(rightController.position, rightController.forward, out hit, maxRayDistance))
            {
                targetPoint = hit.point;
                
                Vector3 directionFromController = (hit.point - rightController.position).normalized;
                Vector3 offsetDirection = Vector3.Cross(directionFromController, Vector3.up).normalized;
                
                targetLightPosition = new Vector3(
                    hit.point.x + offsetDirection.x * lightHorizontalOffset,
                    lightHeight,
                    hit.point.z + offsetDirection.z * lightHorizontalOffset
                );
            }
            else
            {
                targetPoint = rightController.position + rightController.forward * maxRayDistance;
                targetLightPosition = new Vector3(targetPoint.x, lightHeight, targetPoint.z);
            }
            
            transform.position = Vector3.Lerp(transform.position, targetLightPosition, Time.deltaTime * moveSpeed);
            
            Vector3 directionToTarget = (targetPoint - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(directionToTarget);
        }
    }

    void HandleToggleInput()
    {
        if (!canToggle) return;

        if (Input.GetKeyDown(toggleKey))
        {
            ToggleFlashlight();
        }

        if (rightController != null)
        {
            InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            bool buttonPressed;
            
            if (device.TryGetFeatureValue(CommonUsages.primaryButton, out buttonPressed))
            {
                if (buttonPressed && !previousButtonState)
                {
                    ToggleFlashlight();
                }
                previousButtonState = buttonPressed;
            }
        }
    }

    void ToggleFlashlight()
    {
        flashlightOn = !flashlightOn;
        flashlight.enabled = flashlightOn;
    }

    void OnDrawGizmos()
    {
        if (Application.isPlaying && flashlight != null && flashlight.enabled)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
            Gizmos.DrawRay(transform.position, transform.forward * lightRange);
        }
    }
}