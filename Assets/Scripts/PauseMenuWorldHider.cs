using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// PauseMenuWorldHider — 当暂停/菜单面板弹出时，
/// 只隐藏"识别图"和"已拖拽到识别图上的甜品"，
/// 保留待选区域（isInsideFillArea == false）的甜品可见。
///
/// 解决问题：ScreenSpaceCamera 模式下，世界空间 SpriteRenderer(z=0)
/// 渲染在 Canvas 平面之前，会穿透 UI 面板的透明区域。
///
/// 用法：挂到 UIController 上，绑定 homeConfirmPanel 引用。
/// </summary>
public class PauseMenuWorldHider : MonoBehaviour
{
    [Tooltip("暂停/确认返回面板（homeConfirmPanel / Panel）")]
    public GameObject homeConfirmPanel;

    // 记录被隐藏的 GameObject，用于恢复
    private List<GameObject> _hiddenObjects = new List<GameObject>();
    private bool _wasMenuVisible = false;

    void Update()
    {
        if (homeConfirmPanel == null) return;

        bool isVisible = homeConfirmPanel.activeSelf;

        // 状态变化时才操作
        if (isVisible == _wasMenuVisible) return;
        _wasMenuVisible = isVisible;

        if (isVisible)
            HideRelevantObjects();
        else
            RestoreObjects();
    }

    /// <summary>
    /// 只隐藏两类对象：
    ///   1. Tag 为 "FillArea" 的识别图（世界空间，layer != 5）
    ///   2. 已拖拽到识别图上的甜品（通过 IsInsideFillArea 或位置判定）
    /// 待选区域的甜品不隐藏。
    /// </summary>
    void HideRelevantObjects()
    {
        _hiddenObjects.Clear();

        // ---- 先收集所有识别图（世界空间）----
        GameObject[] fillAreas = GameObject.FindGameObjectsWithTag("FillArea");
        List<GameObject> worldFillAreas = new List<GameObject>();
        foreach (var go in fillAreas)
        {
            if (go.layer == 5) continue;  // 跳过 UI layer
            if (!go.activeInHierarchy) continue;
            worldFillAreas.Add(go);
        }

        // ---- 收集所有甜品，判断哪些在识别图上 ----
        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>(true);
        List<GameObject> dessertsOnPlate = new List<GameObject>();

        foreach (var dd in allDesserts)
        {
            if (!dd.gameObject.activeInHierarchy) continue;

            // 方法1：通过 IsInsideFillArea 判定
            if (dd.IsInsideFillArea)
            {
                dessertsOnPlate.Add(dd.gameObject);
                continue;
            }

            // 方法2：通过位置判定（备用：检查甜品是否在任一识别图的 Collider 范围内）
            Collider2D dessertCollider = dd.GetComponent<Collider2D>();
            if (dessertCollider == null) continue;

            foreach (var fillArea in worldFillAreas)
            {
                Collider2D fillCollider = fillArea.GetComponent<Collider2D>();
                if (fillCollider == null) continue;

                // 使用 Overlap 检查甜品是否与识别图重叠
                if (fillCollider.OverlapPoint(dessertCollider.bounds.center) ||
                    dessertCollider.IsTouching(fillCollider))
                {
                    dessertsOnPlate.Add(dd.gameObject);
                    break;
                }
            }
        }

        // ---- 隐藏识别图 ----
        foreach (var go in worldFillAreas)
        {
            go.SetActive(false);
            _hiddenObjects.Add(go);
        }

        // ---- 隐藏盘上的甜品 ----
        foreach (var go in dessertsOnPlate)
        {
            go.SetActive(false);
            _hiddenObjects.Add(go);
        }

        Debug.Log($"[PauseMenuWorldHider] 隐藏了 {_hiddenObjects.Count} 个对象（识别图: {worldFillAreas.Count}, 盘上甜品: {dessertsOnPlate.Count}）");
    }

    /// <summary>恢复所有被隐藏的对象</summary>
    void RestoreObjects()
    {
        foreach (var go in _hiddenObjects)
        {
            if (go != null) go.SetActive(true);
        }
        _hiddenObjects.Clear();

        Debug.Log("[PauseMenuWorldHider] 已恢复识别图及盘上甜品");
    }
}
