using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb; 
    private int count;
    private float movementX;
    private float movementY;
    private bool alarmsTriggered = false;

    public float speed = 0; 
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    
    public AudioClip alarmSound;
    public float alarmDuration = 2f;
    private AudioSource audioSource;
    
    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;
    public float speedUpMultiplier = 1.3f; 
    private AudioSource musicSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
        
        audioSource = gameObject.AddComponent<AudioSource>();
        
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    private void FixedUpdate() 
    {
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);
        rb.AddForce(movement * speed); 
    }

    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            count += 1;
            SetCountText();
        }
        
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject); 
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "Damned to wander these halls for eternity...";
        }
        
        if (other.gameObject.CompareTag("FinalPickup"))
        {
            other.gameObject.SetActive(false);
            StartCoroutine(WinSequence());
        }
    }

    void SetCountText() 
    {
        countText.text = "Target: Energy Cores (" + (4 - count).ToString() + ")";
        
        if (count >= 4 && !alarmsTriggered)
        {
            alarmsTriggered = true;
            StartCoroutine(AlarmSequence());
        }
    }
    
    IEnumerator AlarmSequence()
    {
        
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
        
        if (alarmSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(alarmSound);
        }
        
        if (AlarmLightManager.Instance != null)
        {
            AlarmLightManager.Instance.StartAlarm(alarmDuration);
        }
        
        Time.timeScale = 0.3f; 
        
        yield return new WaitForSecondsRealtime(alarmDuration);
        
        Time.timeScale = 1f;
        
        if (musicSource != null)
        {
            musicSource.pitch = speedUpMultiplier; 
            musicSource.UnPause();
        }
        
        if (DoorManager.Instance != null)
        {
            DoorManager.Instance.OpenRedDoors();
        }
        
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.ActivateAllEnemies();
        }
    }
    
    IEnumerator WinSequence()
    {
        
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.ExplodeAllEnemies();
        }
        
        yield return new WaitForSeconds(1f);
        
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You have freed these damned souls...";
        
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
        
    }
}