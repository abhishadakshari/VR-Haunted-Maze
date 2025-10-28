using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    
    public Material enragedEnemyMaterial; 
    public float enragedSpeed = 4f;
    
    public AudioClip explosionSound;
    
    private List<EnemyMovement> allEnemies = new List<EnemyMovement>();
    private AudioSource audioSource;
    
    void Awake()
    {
        Instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    void Start()
    {
        EnemyMovement[] enemies = FindObjectsOfType<EnemyMovement>();
        allEnemies.AddRange(enemies);
        
    }
    
    public void ActivateAllEnemies()
    {
        
        foreach (EnemyMovement enemy in allEnemies)
        {
            if (enemy != null)
            {
                enemy.SetEnragedMode(true, enragedEnemyMaterial, enragedSpeed);
            }
        }
    }
    
    public void ExplodeAllEnemies()
    {
        
        foreach (EnemyMovement enemy in allEnemies)
        {
            if (enemy != null && enemy.gameObject != null)
            {
                StartCoroutine(ExplodeEnemy(enemy.gameObject));
            }
        }
    }
    
    IEnumerator ExplodeEnemy(GameObject enemy)
    {
       
        
        CreateSimpleExplosion(enemy.transform.position);
        
        
        if (explosionSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(explosionSound);
        }
                Destroy(enemy);
        
        yield return null;
    }
    
    void CreateSimpleExplosion(Vector3 position)
    {
        GameObject explosionObj = new GameObject("Explosion");
        explosionObj.transform.position = position;
        
        ParticleSystem ps = explosionObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1f;
        main.startSpeed = 5f;
        main.startSize = 0.5f;
        main.startColor = new Color(1f, 0.5f, 0f, 1f); 
        
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 50) });
        
        ps.Play();
        Destroy(explosionObj, 2f);
    }
}