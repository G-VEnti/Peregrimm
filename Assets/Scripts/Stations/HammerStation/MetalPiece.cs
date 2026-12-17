using System;
using System.Collections.Generic;
using UnityEngine;

public class MetalPiece : MonoBehaviour
{
    [SerializeField] private HammeringPoint[] points;

    public Action onPieceCompleted;
    private List<HammeringPoint> activePoints = new List<HammeringPoint>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        ResetPoints();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetPoints()
    {
        activePoints.Clear();

        foreach (HammeringPoint point in points)
        {
            activePoints.Add(point);
            point.Initialize(HandlePointCompleted);
        }
    }

    private void HandlePointCompleted(HammeringPoint point)
    {
        activePoints.Remove(point);

        if (activePoints.Count == 0)
        {
            Debug.Log("Finished");
            onPieceCompleted?.Invoke();
        }
    }
}
