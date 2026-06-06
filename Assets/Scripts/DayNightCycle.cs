using UnityEngine;
using System;
using System.Collections.Generic;

public class DayNightCycle : MonoBehaviour
{
 
    [SerializeField] private float dayDurationInSeconds = 60f; // Длительность суток в секундах
    
    [SerializeField] private Color nightSkyColor = new Color(0.05f, 0.05f, 0.15f);
    [SerializeField] private Color morningSkyColor = new Color(0.8f, 0.5f, 0.3f);
    [SerializeField] private Color daySkyColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private Color eveningSkyColor = new Color(0.9f, 0.5f, 0.3f);
    
    [SerializeField] private Vector2 nightSunPosition = new Vector2(-10f, -5f);   
    [SerializeField] private Vector2 morningSunPosition = new Vector2(-5f, 2f);   
    [SerializeField] private Vector2 daySunPosition = new Vector2(0f, 8f);        
    [SerializeField] private Vector2 eveningSunPosition = new Vector2(5f, 2f);     
    
    
    [SerializeField] private float currentNormalizedTime = 0f;
    
    public event Action<float, TimeOfDay> OnTimeChanged;
    
    public TimeOfDay CurrentPhase { get; private set; }
    
    private float quarterDuration;
    
    public float DayDuration => dayDurationInSeconds;
    
    private void Awake()
    {
        quarterDuration = dayDurationInSeconds / 4f;
        CurrentPhase = GetPhaseFromNormalizedTime(currentNormalizedTime);
    }
    
    private void Update()
    {

        currentNormalizedTime += Time.deltaTime / dayDurationInSeconds;
        
        if (currentNormalizedTime >= 1f)
        {
            currentNormalizedTime -= 1f;
        }
        
        TimeOfDay newPhase = GetPhaseFromNormalizedTime(currentNormalizedTime);
        
        if (newPhase != CurrentPhase)
        {
            CurrentPhase = newPhase;
        }
        OnTimeChanged?.Invoke(currentNormalizedTime, CurrentPhase);
    }
    
    private TimeOfDay GetPhaseFromNormalizedTime(float time)
    {
        if (time < 0.25f)
            return TimeOfDay.Night;
        else if (time < 0.5f)
            return TimeOfDay.Morning;
        else if (time < 0.75f)
            return TimeOfDay.Day;
        else
            return TimeOfDay.Evening;
    }
    
  
    public float GetTimeInCurrentPhase()
    {
        float phaseTime = currentNormalizedTime * dayDurationInSeconds;
        float phaseStart = (int)CurrentPhase * quarterDuration;
        return phaseTime - phaseStart;
    }
    
    public float GetNormalizedTimeInPhase()
    {
        return GetTimeInCurrentPhase() / quarterDuration;
    }
    
    public Color GetCurrentSkyColor()
    {
        float phaseProgress = GetNormalizedTimeInPhase();
        
        switch (CurrentPhase)
        {
            case TimeOfDay.Night:
                return Color.Lerp(nightSkyColor, morningSkyColor, phaseProgress);
            case TimeOfDay.Morning:
                return Color.Lerp(morningSkyColor, daySkyColor, phaseProgress);
            case TimeOfDay.Day:
                return Color.Lerp(daySkyColor, eveningSkyColor, phaseProgress);
            case TimeOfDay.Evening:
                return Color.Lerp(eveningSkyColor, nightSkyColor, phaseProgress);
            default:
                return daySkyColor;
        }
    }
    
    public Vector2 GetCurrentSunPosition()
    {
        float phaseProgress = GetNormalizedTimeInPhase();
        
        switch (CurrentPhase)
        {
            case TimeOfDay.Night:
                return Vector2.Lerp(nightSunPosition, morningSunPosition, phaseProgress);
            case TimeOfDay.Morning:
                return Vector2.Lerp(morningSunPosition, daySunPosition, phaseProgress);
            case TimeOfDay.Day:
                return Vector2.Lerp(daySunPosition, eveningSunPosition, phaseProgress);
            case TimeOfDay.Evening:
                return Vector2.Lerp(eveningSunPosition, nightSunPosition, phaseProgress);
            default:
                return daySunPosition;
        }
    }
    
    public float GetStarsAlpha()
    {
        float phaseProgress = GetNormalizedTimeInPhase();
        
        switch (CurrentPhase)
        {
            case TimeOfDay.Night:
                return 1f;
            case TimeOfDay.Morning:
                return Mathf.Lerp(1f, 0f, phaseProgress);
            case TimeOfDay.Day:
                return 0f;
            case TimeOfDay.Evening:
                return Mathf.Lerp(0f, 1f, phaseProgress);
            default:
                return 0f;
        }
    }
}