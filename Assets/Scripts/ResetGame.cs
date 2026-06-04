using UnityEngine;

/// <summary>
/// 重置/重玩 — 把所有甜品归回初始位置，清零进度条，关闭弹窗。
///
/// 挂载位置：ResetButton（Button 组件同对象）
/// </summary>
[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ResetGame : MonoBehaviour
{
    [Header("引用")]
    [Tooltip("FillProgress 脚本引用")]
    public FillProgress fillProgress;

    [Tooltip("ChefDialog 弹窗引用（可选，重置时自动关闭）")]
    public ChefDialog chefDialog;

    [Tooltip("提交成功面板（可选，重置时关闭）")]
    public GameObject successPanel;

    void Awake()
    {
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OnResetClicked);
    }

    void OnResetClicked()
    {
        // 1. 把所有甜品归位
        DragDessert[] all = FindObjectsOfType<DragDessert>();
        foreach (var d in all)
        {
            d.transform.position   = d.initialPosition;
            d.transform.rotation   = d.initialRotation;
            d.transform.localScale = d.initialScale;
        }

        // 2. 清零进度条（立刻，不走动画）
        if (fillProgress != null)
            fillProgress.SetProgressImmediately(0f);

        // 3. 关闭弹窗
        chefDialog?.HideImmediate();

        // 4. 关闭成功面板
        if (successPanel != null)
            successPanel.SetActive(false);

        Debug.Log("[PartC] 关卡已重置");
    }
}
