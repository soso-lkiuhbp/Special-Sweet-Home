using UnityEngine;

public class TransformControl : MonoBehaviour
{
    public float rotateSpeed = 100f;
    public float zoomSpeed = 0.1f;

    // 是否被选中（由鼠标点击决定）
    [HideInInspector] public bool isSelected = false;

    void Update()
    {
        // 只有当前选中的甜品才响应键盘和滚轮
        if (!isSelected) return;

        // A / D 旋转（绕 Z 轴）
        float rotate = Input.GetAxis("Horizontal");
        transform.Rotate(0, 0, -rotate * rotateSpeed * Time.deltaTime);

        // 鼠标滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        float newScale = transform.localScale.x + scroll * zoomSpeed;
        newScale = Mathf.Clamp(newScale, 0.5f, 2.0f);
        transform.localScale = Vector3.one * newScale;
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
}