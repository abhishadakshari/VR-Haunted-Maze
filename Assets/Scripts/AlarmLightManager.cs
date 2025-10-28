using System.Collections;
using UnityEngine;

public class AlarmLightManager : MonoBehaviour
{
    public static AlarmLightManager Instance;
    
    public Light[] alarmLights; 
    public float flashSpeed = 0.2f;
    public Color alarmColor = Color.red;
    
    private bool isAlarming = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    public void StartAlarm(float duration)
    {
        if (!isAlarming)
        {
            StartCoroutine(AlarmFlash(duration));
        }
    }
    
    IEnumerator AlarmFlash(float duration)
    {
        isAlarming = true;
        float elapsed = 0f;
        
        if (alarmLights == null || alarmLights.Length == 0)
        {
            CreateAlarmLights();
        }
        
        while (elapsed < duration)
        {
            foreach (Light light in alarmLights)
            {
                if (light != null)
                {
                    light.enabled = true;
                    light.color = alarmColor;
                    light.intensity = 10f;
                }
            }
            
            yield return new WaitForSecondsRealtime(flashSpeed);
            
            foreach (Light light in alarmLights)
            {
                if (light != null)
                {
                    light.enabled = false;
                }
            }
            
            yield return new WaitForSecondsRealtime(flashSpeed);
            
            elapsed += flashSpeed * 2;
        }
        
        foreach (Light light in alarmLights)
        {
            if (light != null)
            {
                light.enabled = false;
            }
        }
        
        isAlarming = false;
    }
    
    void CreateAlarmLights()
    {
        alarmLights = new Light[4];
        Vector3[] positions = new Vector3[]
        {
            new Vector3(-18, 5, -18),
            new Vector3(18, 5, -18),
            new Vector3(-18, 5, 18),
            new Vector3(18, 5, 18)
        };
        
        for (int i = 0; i < 4; i++)
        {
            GameObject lightObj = new GameObject($"AlarmLight_{i}");
            lightObj.transform.position = positions[i];
            lightObj.transform.parent = transform;
            
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 30f;
            light.intensity = 2f;
            light.color = alarmColor;
            light.enabled = false;
            
            alarmLights[i] = light;
        }
    }
}