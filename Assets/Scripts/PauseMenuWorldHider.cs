using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// PauseMenuWorldHider — 当暂停/菜单面板弹出时，
/// 隐藏"识别图"和"所有甜品"，
/// 关闭菜单时恢复。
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
    /// 隐藏两类对象：
    ///   1. Tag 为 "FillArea" 的识别图（世界空间，layer != 5）
    ///   2. 所有甜品（DragDessert）
    /// </summary>
    void HideRelevantObjects()
    {
        _hiddenObjects.Clear();

        // ---- 1. 隐藏所有识别图（世界空间）----
        GameObject[] fillAreas = GameObject.FindGameObjectsWithTag("FillArea");
        int fillAreaCount = 0;
        foreach (var go in fillAreas)
        {
            if (go.layer == 5) continue;  // 跳过 UI layer
            if (!go.activeInHierarchy) continue;
            go.SetActive(false);
            _hiddenObjects.Add(go);
            fillAreaCount++;
        }

        // ---- 2. 隐藏所有甜品 ----
        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>(true);
        int dessertCount = 0;
        foreach (var dd in allDesserts)
        {
            if (!dd.gameObject.activeInHierarchy) continue;
            dd.gameObject.SetActive(false);
            _hiddenObjects.Add(dd.gameObject);
            dessertCount++;
        }

        Debug.Log($"[PauseMenuWorldHider] 隐藏了 {_hiddenObjects.Count} 个对象（识别图: {fillAreaCount}, 甜品: {dessertCount}）");
    }

    /// <summary>恢复所有被隐藏的对象</summary>
    void RestoreObjects()
    {
        foreach (var go in _hiddenObjects)
        {
            if (go != null) go.SetActive(true);
        }
        _hiddenObjects.Clear();

        Debug.Log("[PauseMenuWorldHider] 已恢复识别图及所有甜品");
    }
}
