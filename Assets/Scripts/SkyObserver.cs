using UnityEngine;

public class SkyObserver : MonoBehaviour, ITimeObserver
{
    [SerializeField] private Camera mainCamera;
    
    private DayNightCycle dayNightCycle;
    
    private void Start()
    {
        dayNightCycle = FindObjectOfType<DayNightCycle>();
        
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        if (dayNightCycle != null)
        {
            dayNightCycle.OnTimeChanged += OnTimeChanged;
            OnTimeChanged(0, TimeOfDay.Night);
        }
    }
    
    public void OnTimeChanged(float normalizedTime, TimeOfDay phase)
    {
        
        Color targetColor = dayNightCycle.GetCurrentSkyColor();
        
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = targetColor;
        }
    }
    
    private void OnDestroy()
    {
        if (dayNightCycle != null)
        {
            dayNightCycle.OnTimeChanged -= OnTimeChanged;
        }
    }
}