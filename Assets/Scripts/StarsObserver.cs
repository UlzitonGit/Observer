using UnityEngine;
using System.Collections.Generic;

public class StarsObserver : MonoBehaviour, ITimeObserver
{
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private int starCount = 50;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-8f, 0f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(8f, 6f);
    [SerializeField] private float minStarSize = 0.05f;
    [SerializeField] private float maxStarSize = 0.15f;
    
    private List<SpriteRenderer> stars = new List<SpriteRenderer>();
    private DayNightCycle dayNightCycle;
    
    private void Start()
    {
        dayNightCycle = FindObjectOfType<DayNightCycle>();
        CreateStars();
        
        if (dayNightCycle != null)
        {
            dayNightCycle.OnTimeChanged += OnTimeChanged;
            OnTimeChanged(0, TimeOfDay.Night);
        }
    }
    
    private void CreateStars()
    {
        
        for (int i = 0; i < starCount; i++)
        {
            Vector2 randomPosition = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );
            
            GameObject star = Instantiate(starPrefab, randomPosition, Quaternion.identity);
            star.transform.SetParent(transform);
            
            float randomSize = Random.Range(minStarSize, maxStarSize);
            star.transform.localScale = Vector3.one * randomSize;
            
            star.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            
            SpriteRenderer renderer = star.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                stars.Add(renderer);
            }
        }
    }
    
    public void OnTimeChanged(float normalizedTime, TimeOfDay phase)
    {
        if (dayNightCycle == null) return;
        
        float targetAlpha = dayNightCycle.GetStarsAlpha();
        
        foreach (SpriteRenderer star in stars)
        {
            if (star != null)
            {
                Color color = star.color;
                color.a = targetAlpha;
                star.color = color;
            }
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