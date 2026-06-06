using UnityEngine;

public class SunObserver : MonoBehaviour, ITimeObserver
{
    [SerializeField] private Transform sunTransform;
    [SerializeField] private SpriteRenderer sunSprite;
    
    private DayNightCycle dayNightCycle;
    
    private void Start()
    {
        dayNightCycle = FindObjectOfType<DayNightCycle>();
        if (dayNightCycle != null)
        {
            dayNightCycle.OnTimeChanged += OnTimeChanged;
            OnTimeChanged(0, TimeOfDay.Night);
        }
    }
    
    public void OnTimeChanged(float normalizedTime, TimeOfDay phase)
    {
        if (dayNightCycle == null) return;
        
        Vector2 targetPosition = dayNightCycle.GetCurrentSunPosition();
        
        if (sunTransform != null)
        {
            Vector3 newPosition = new Vector3(targetPosition.x, targetPosition.y, sunTransform.position.z);
            sunTransform.position = newPosition;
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