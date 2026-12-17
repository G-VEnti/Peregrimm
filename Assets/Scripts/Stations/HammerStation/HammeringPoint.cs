using System;
using UnityEngine;
using UnityEngine.UI;

public class HammeringPoint : MonoBehaviour
{
    private Button btn;
    private Vector3 baseScale;
    private float maxHits = 5;
    private float hitsRemaining = 5;
    private Action<HammeringPoint> onComplete;
    private bool isInitialized;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        CacheReferences();
    }

    private void CacheReferences()
    {
        if (isInitialized) return;

        btn = GetComponent<Button>();
        baseScale = transform.localScale;
        btn.onClick.AddListener(HammerHit);
        isInitialized = true;
    }

    public void Initialize(Action<HammeringPoint> handlePointCompleted)
    {
        gameObject.SetActive(true);
        CacheReferences();
        
        hitsRemaining = maxHits;
        onComplete = handlePointCompleted;
        transform.localScale = baseScale;
    }

    private void HammerHit()
    {
        hitsRemaining--;

        if (hitsRemaining <= 0)
        {
            gameObject.SetActive(false);
            onComplete?.Invoke(this);
            return;
        }

        float scaleFactor = Mathf.Lerp(0.3f, 1f, hitsRemaining / maxHits);
        transform.localScale = baseScale * scaleFactor;
    }
}
