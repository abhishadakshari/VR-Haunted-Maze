using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private bool isTracking = false;
    private Vector3 frozenPosition;
    private bool isEnraged = false;
    private Material originalMaterial;
    private float originalSpeed;
    
    public float ghostSpeed = 2.0f;
    
    void Start()
    {
        frozenPosition = transform.localPosition;

        originalSpeed = ghostSpeed;
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            originalMaterial = renderer.material;
        }
    }
    
    void Update()
    {
        if (isEnraged && player != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * ghostSpeed * Time.deltaTime;
            
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
        else if (isTracking && player != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * ghostSpeed * Time.deltaTime;
            
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
      
    }
        
    void LateUpdate()
    {
        Vector3 currentEuler = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(0, currentEuler.y, 0);
    }
    
    public void ActivateTracking(bool active)
    {
        isTracking = active;
        
        if (!active)
        {
            frozenPosition = transform.localPosition;
        }
    }

    public void SetEnragedMode(bool enraged, Material enragedMaterial, float newSpeed)
    {
        isEnraged = enraged;
        
        if (enraged)
        {
            MeshRenderer renderer = GetComponent<MeshRenderer>();
            if (renderer != null && enragedMaterial != null)
            {
                renderer.material = enragedMaterial;
            }
            
            ghostSpeed = newSpeed;
            
            ActivateTracking(true);
            
        }
    }

}