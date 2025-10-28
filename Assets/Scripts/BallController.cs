using UnityEngine;

public class BallController : MonoBehaviour
{
    public Transform platform;
    
    public float forceMultiplier = 30f;
    
    public float forwardBackMultiplier = 1f;  
    public float leftRightMultiplier = 1f;    
    
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (platform == null || rb == null) return;

        Vector3 platformForward = platform.forward;
        Vector3 platformRight = platform.right;
        
        float tiltX = Vector3.Dot(platformRight, Vector3.down);
        float tiltZ = Vector3.Dot(platformForward, Vector3.down);

        Vector3 force = new Vector3(
            tiltX * forceMultiplier * leftRightMultiplier, 
            0, 
            tiltZ * forceMultiplier * forwardBackMultiplier
        );
        
        rb.AddForce(force, ForceMode.Force);
    }
}