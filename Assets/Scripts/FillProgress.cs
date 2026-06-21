using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class FillProgress : MonoBehaviour
{
    public Slider progressSlider;

    [Header("胜利阈值")]
    public float winThreshold = 0.4f;

    [Header("DOTween动画设置")]
    public float tweenDuration = 0.5f;

    [Header("面积采样设置")]
    public int sampleResolution = 30;

    private Collider2D fillAreaCollider;
    private float fillAreaTotalArea = 0f;
    private float currentCoverage = 0f;

    void Start()
    {
        GameObject fillAreaObj = GameObject.FindGameObjectWithTag("FillArea");
        if (fillAreaObj != null)
        {
            fillAreaCollider = fillAreaObj.GetComponent<Collider2D>();
            if (fillAreaCollider != null)
            {
                fillAreaTotalArea = CalculateColliderArea(fillAreaCollider);
                Debug.Log($"填充区域总面积: {fillAreaTotalArea}");
            }
            else
                Debug.LogError("FillArea 物体缺少 Collider2D 组件！");
        }
        else
            Debug.LogError("场景中没有 Tag 为 FillArea 的物体！");

        if (progressSlider != null)
        {
            progressSlider.maxValue = 1f;
            progressSlider.value = 0f;
        }

        RecalculateCoverage();
    }

    public void RecalculateCoverage()
    {
        if (fillAreaCollider == null || fillAreaTotalArea <= 0f) return;

        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>();
        float totalOverlap = 0f;

        foreach (var dessert in allDesserts)
        {
            totalOverlap += CalculateOverlapArea(dessert);
        }

        currentCoverage = totalOverlap / fillAreaTotalArea;
        currentCoverage = Mathf.Clamp01(currentCoverage);

        if (progressSlider != null)
        {
            progressSlider.DOValue(currentCoverage, tweenDuration)
                         .SetEase(Ease.OutQuad);
        }

        if (currentCoverage >= winThreshold)
        {
            Debug.Log($"胜利！当前覆盖率 {currentCoverage:P2} 达到阈值 {winThreshold:P2}");
        }
    }

    /// <summary>
    /// 立即设置进度条的值（不带动画），用于重置游戏
    /// </summary>
    public void SetProgressImmediately(float value)
    {
        if (progressSlider != null)
        {
            // 杀死当前正在播放的动画，防止动画干扰
            progressSlider.DOKill();
            progressSlider.value = value;
            currentCoverage = value;
        }
    }

    private float CalculateColliderArea(Collider2D coll)
    {
        if (coll is PolygonCollider2D poly)
        {
            return GetPolygonArea(poly.points);
        }
        else if (coll is CompositeCollider2D composite)
        {
            float total = 0f;
            int pathCount = composite.pathCount;
            for (int i = 0; i < pathCount; i++)
            {
                Vector2[] points = new Vector2[composite.GetPathPointCount(i)];
                composite.GetPath(i, points);
                total += GetPolygonArea(points);
            }
            return total;
        }
        else
        {
            Debug.LogWarning("FillArea 的 Collider2D 不是 PolygonCollider2D 或 CompositeCollider2D，面积计算不准确！");
            Bounds bounds = coll.bounds;
            return bounds.size.x * bounds.size.y;
        }
    }

    private float GetPolygonArea(Vector2[] points)
    {
        if (points.Length < 3) return 0f;
        float area = 0f;
        for (int i = 0; i < points.Length; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[(i + 1) % points.Length];
            area += a.x * b.y - b.x * a.y;
        }
        return Mathf.Abs(area) * 0.5f;
    }

    private float CalculateOverlapArea(DragDessert dessert)
    {
        Collider2D dessertCollider = dessert.GetComponent<Collider2D>();
        if (dessertCollider == null) return 0f;

        Bounds bounds = dessertCollider.bounds;
        float stepX = bounds.size.x / sampleResolution;
        float stepY = bounds.size.y / sampleResolution;

        int hitCount = 0;
        int totalPoints = 0;

        for (int i = 0; i <= sampleResolution; i++)
        {
            float x = bounds.min.x + i * stepX;
            for (int j = 0; j <= sampleResolution; j++)
            {
                float y = bounds.min.y + j * stepY;
                Vector2 point = new Vector2(x, y);
                totalPoints++;

                if (!dessertCollider.OverlapPoint(point)) continue;
                if (fillAreaCollider.OverlapPoint(point)) hitCount++;
            }
        }

        float overlapRatio = (float)hitCount / totalPoints;
        float dessertArea = bounds.size.x * bounds.size.y;
        return dessertArea * overlapRatio;
    }
}