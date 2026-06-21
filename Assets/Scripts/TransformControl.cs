using UnityEngine;

public class TransformControl : MonoBehaviour
{
    public float rotateSpeed = 100f;
    public float zoomSpeed = 0.1f;

    // 是否被选中（由鼠标点击决定）
    [HideInInspector] public bool isSelected = false;

    // 用于检测旋转/缩放是否结束
    private Quaternion lastRotation;
    private Vector3 lastScale;
    private float lastChangeTime;
    private bool isChanging = false;

    void Start()
    {
        lastRotation = transform.rotation;
        lastScale = transform.localScale;
    }

    void Update()
    {
        // 只有当前选中的甜品才响应键盘和滚轮
        if (!isSelected) return;

        bool changed = false;

        // A / D 旋转（绕 Z 轴）
        float rotate = Input.GetAxis("Horizontal");
        if (Mathf.Abs(rotate) > 0.01f)
        {
            changed = true;
            transform.Rotate(0, 0, -rotate * rotateSpeed * Time.deltaTime);
        }

        // 鼠标滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            changed = true;
            float newScale = transform.localScale.x + scroll * zoomSpeed;
            newScale = Mathf.Clamp(newScale, 0.5f, 2.0f);
            transform.localScale = Vector3.one * newScale;
        }

        // 记录变化时间
        if (changed)
        {
            isChanging = true;
            lastChangeTime = Time.time;
            lastRotation = transform.rotation;
            lastScale = transform.localScale;
        }
        else if (isChanging && Time.time - lastChangeTime > 0.1f)
        {
            // 变化停止超过0.1秒，通知面积更新
            isChanging = false;
            NotifyAreaChanged();
        }
    }

    // 鼠标点击时选中此甜品，并取消其他甜品的选中状态
    void OnMouseDown()
    {
        // 取消场景中所有甜品的 isSelected
        TransformControl[] allDesserts = FindObjectsOfType<TransformControl>();
        foreach (var dessert in allDesserts)
        {
            dessert.isSelected = false;
        }
        // 选中当前
        isSelected = true;
    }

    /// <summary>
    /// 通知 FillProgress 重新计算所有甜品的覆盖面积
    /// </summary>
    private void NotifyAreaChanged()
    {
        FillProgress fp = FindObjectOfType<FillProgress>();
        if (fp != null)
        {
            fp.RecalculateCoverage();
        }
    }
}