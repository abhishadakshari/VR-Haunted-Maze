using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public static DoorManager Instance;
    public Material greenDoorMaterial; 
    
    void Awake()
    {
        Instance = this;
    }
    
    public void OpenRedDoors()
    {
       
        GameObject[] redDoors = GameObject.FindGameObjectsWithTag("RedDoor");
        
        foreach (GameObject door in redDoors)
        {
            
            MeshRenderer renderer = door.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material = greenDoorMaterial;
            }
            
            
            BoxCollider collider = door.GetComponent<BoxCollider>();
            if (collider != null)
            {
                Destroy(collider);
            }
            
           
            door.tag = "Untagged";
        }
    }
}