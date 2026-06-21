using UnityEngine;
using System.Collections.Generic;

public class DragDessert : MonoBehaviour
{
    private Vector3 offset;
    private bool isDragging = false;
    private Collider2D myCollider;
    private FillProgress progressManager;

    public float contribution = 1f;          // 仍保留，可能用于其他系统（如关卡）
    private bool isInsideFillArea = false;

    // 素材名称 & 状态暴露
    [Tooltip("素材名称，需与 SimpleHoverHighlight.dessertName 一致")]
    public string dessertName = "";
    public bool IsInsideFillArea => isInsideFillArea;

    // 初始状态记录（复位用）
    [HideInInspector] public Vector3 initialPosition;
    [HideInInspector] public Quaternion initialRotation;
    [HideInInspector] public Vector3 initialScale;

    // 分离参数（保持原有功能）
    public int separationIterations = 2;
    public float separationForce = 0.2f;

    // 用于检测旋转/缩放结束的辅助变量
    private Quaternion lastRotation;
    private Vector3 lastScale;
    private float lastChangeTime;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        progressManager = FindObjectOfType<FillProgress>();

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;

        lastRotation = transform.rotation;
        lastScale = transform.localScale;
    }

    void Update()
    {
        // 检测旋转或缩放是否发生变化（非拖拽期间）
        if (!isDragging)
        {
            bool changed = (transform.rotation != lastRotation) || (transform.localScale != lastScale);
            if (changed)
            {
                lastChangeTime = Time.time;
                lastRotation = transform.rotation;
                lastScale = transform.localScale;
            }
            // 如果变化已经停止超过0.1秒，则通知面积更新
            if (changed == false && Time.time - lastChangeTime > 0.1f && lastChangeTime != 0f)
            {
                NotifyAreaChanged();
                lastChangeTime = 0f;
            }
        }
    }

    void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPos();
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;
        transform.position = GetMouseWorldPos() + offset;
    }

    void OnMouseUp()
    {
        isDragging = false;
        if (isInsideFillArea)
        {
            SeparateFromOthers();
        }
        // 拖拽结束后更新覆盖面积
        NotifyAreaChanged();
    }

    /// <summary>
    /// 通知 FillProgress 重新计算所有甜品的覆盖面积
    /// </summary>
    private void NotifyAreaChanged()
    {
        if (progressManager != null)
            progressManager.RecalculateCoverage();
    }

    /// <summary>
    /// 区域内甜品分离逻辑（保持不变）
    /// </summary>
    private void SeparateFromOthers()
    {
        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>();
        List<DragDessert> others = new List<DragDessert>();
        foreach (var d in allDesserts)
        {
            if (d != this && d.isInsideFillArea)
                others.Add(d);
        }

        for (int iter = 0; iter < separationIterations; iter++)
        {
            bool anyOverlap = false;
            foreach (var other in others)
            {
                if (other == null || other == this) continue;
                if (other.myCollider == null || other.myCollider == myCollider) continue;

                ColliderDistance2D dist = myCollider.Distance(other.myCollider);
                if (dist.isOverlapped)
                {
                    anyOverlap = true;
                    Vector2 pushDir = (transform.position - other.transform.position).normalized;
                    float overlapDepth = -dist.distance;
                    transform.Translate(pushDir * overlapDepth * separationForce, Space.World);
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
            // 不再调用 progressManager.AddProgress，进度改为面积驱动
            // 但进入区域后需要刷新一次面积
            NotifyAreaChanged();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("FillArea") && isInsideFillArea)
        {
            isInsideFillArea = false;
            // 离开区域同样刷新面积
            NotifyAreaChanged();
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
}