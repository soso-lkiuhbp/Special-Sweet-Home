using UnityEngine;
using System.Collections.Generic;

public class DragDessert : MonoBehaviour
{
    private Vector3 offset;
    private bool isDragging = false;
    private Collider2D myCollider;
    private FillProgress progressManager;

    public float contribution = 1f;
    private bool isInsideFillArea = false;

    // ---- C 部分新增：素材名称 & 状态暴露 ----
    [Tooltip("素材名称，需与 SimpleHoverHighlight.dessertName 一致（关卡2/3判定用）")]
    public string dessertName = "";

    /// <summary>当前是否在盘子 FillArea 触发区内（供 SubmitManager 查询）</summary>
    public bool IsInsideFillArea => isInsideFillArea;

    /// <summary>记录初始位置，供 ResetGame 复位用</summary>
    [HideInInspector] public Vector3 initialPosition;
    [HideInInspector] public Quaternion initialRotation;
    [HideInInspector] public Vector3 initialScale;
    // ---- C 部分新增 END ----

    // 分离参数
    public int separationIterations = 1;    // 迭代次数
    public float separationForce = 0.01f;    // 分离力度

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        progressManager = FindObjectOfType<FillProgress>();

        // 记录初始 Transform（供 ResetGame 复位）
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale    = transform.localScale;
    }

    void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPos();
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;
        // 拖拽时完全自由，不做任何重叠检测
        transform.position = GetMouseWorldPos() + offset;
    }

    void OnMouseUp()
    {
        isDragging = false;

        // 只在填充区域内进行分离（避免区域外也自动调整）
        if (isInsideFillArea)
        {
            SeparateFromOthers();
        }
    }

    /// <summary>
    /// 将该甜品与区域内其他重叠的甜品互相弹开（仅调整位置，不产生速度）
    /// </summary>
    private void SeparateFromOthers()
    {
        // 获取所有其他甜品（排除自身）
        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>();
        List<DragDessert> others = new List<DragDessert>();
        foreach (var d in allDesserts)
        {
            if (d != this && d.isInsideFillArea)   // 只与也在区域内的甜品分离
                others.Add(d);
        }

        for (int iter = 0; iter < separationIterations; iter++)
        {
            bool anyOverlap = false;
            foreach (var other in others)
            {
                // 防御：跳过自身、null collider、或与自身相同的 collider
                if (other == null || other == this) continue;
                if (other.myCollider == null || other.myCollider == myCollider) continue;

                ColliderDistance2D dist = myCollider.Distance(other.myCollider);
                if (dist.isOverlapped)
                {
                    anyOverlap = true;
                    // 计算推开方向（从 other 指向 this）
                    Vector2 pushDir = (transform.position - other.transform.position).normalized;
                    float overlapDepth = -dist.distance; // 正数表示重叠深度
                    // 移动当前甜品
                    transform.Translate(pushDir * overlapDepth * separationForce, Space.World);
                    // 同时也移动另一个甜品（可选，避免单向移动）
                    other.transform.Translate(-pushDir * overlapDepth * separationForce, Space.World);
                }
            }
            if (!anyOverlap) break;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FillArea") && !isInsideFillArea)
        {
            isInsideFillArea = true;
            if (progressManager != null)
                progressManager.AddProgress(contribution);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("FillArea") && isInsideFillArea)
        {
            isInsideFillArea = false;
            if (progressManager != null)
                progressManager.SubtractProgress(contribution);
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
}