using UnityEngine;

public class CellTrigger : MonoBehaviour
{
    public int cellNumber; 
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyMovement[] enemies = GetComponentsInChildren<EnemyMovement>();
            foreach (EnemyMovement enemy in enemies)
            {
                enemy.ActivateTracking(true);
            }
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyMovement[] enemies = GetComponentsInChildren<EnemyMovement>();
            foreach (EnemyMovement enemy in enemies)
            {
                enemy.ActivateTracking(false);
            }
        }
    }
}