using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// C 部分主控 — 提交按钮三步判定。
/// 对接 FillProgress（进度）和 DragDessert（素材名/位置）。
///
/// 挂载位置：SubmitButton 上（Button 组件同对象）
/// </summary>
[RequireComponent(typeof(Button))]
public class SubmitManager : MonoBehaviour
{
    // ---- 关卡类型 ----
    public enum LevelType { Level1_Basic, Level2_Forbidden, Level3_Count }

    [Header("关卡设置")]
    [Tooltip("当前关卡类型")]
    public LevelType currentLevel = LevelType.Level1_Basic;

    [Header("关卡2 — 禁用素材")]
    [Tooltip("关卡2：禁止出现在盘子中的素材名称（与 DragDessert.dessertName 一致）")]
    public List<string> forbiddenNames = new List<string>();

    [Header("关卡3 — 数量要求")]
    [Tooltip("关卡3：要求的素材名称（与 DragDessert.dessertName 一致）")]
    public string requiredName = "";
    [Tooltip("关卡3：该素材至少需要的数量")]
    public int requiredCount = 3;

    [Header("引用")]
    [Tooltip("FillProgress 脚本所在 GameObject（Slider 父节点）")]
    public FillProgress fillProgress;
    [Tooltip("厨师长弹窗脚本")]
    public ChefDialog chefDialog;
    [Tooltip("提交成功后显示的面板（可选）")]
    public GameObject successPanel;

    // 按钮本体
    private Button _btn;

    void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(OnSubmitClicked);
    }

    void Update()
    {
        // 进度不足时按钮变灰（不禁用，点了才给提示）
        if (fillProgress != null && fillProgress.progressSlider != null)
        {
            bool passed = IsProgressPassed();
            Color c = _btn.image != null ? _btn.image.color : Color.white;
            c.a = passed ? 1f : 0.45f;
            if (_btn.image != null) _btn.image.color = c;
        }
    }

    // ============================================================
    //  提交主流程
    // ============================================================
    void OnSubmitClicked()
    {
        // ---- 步骤 1：进度检查 ----
        if (!IsProgressPassed())
        {
            chefDialog?.Show("未完成");
            return;
        }

        // ---- 步骤 2：禁用素材检查（关卡2） ----
        if (currentLevel == LevelType.Level2_Forbidden)
        {
            List<string> inPlate = GetNamesInPlate();
            foreach (string forbidden in forbiddenNames)
            {
                if (inPlate.Contains(forbidden))
                {
                    chefDialog?.Show($"未完成：不能包含{forbidden}");
                    return;
                }
            }
        }

        // ---- 步骤 3：数量检查（关卡3） ----
        if (currentLevel == LevelType.Level3_Count)
        {
            int count = CountInPlate(requiredName);
            if (count < requiredCount)
            {
                chefDialog?.Show($"未完成：需要{requiredCount}个{requiredName}，当前只有{count}个");
                return;
            }
        }

        // ---- 全部通过 ----
        OnSuccess();
    }

    // ============================================================
    //  辅助：进度是否过线
    // ============================================================
    bool IsProgressPassed()
    {
        if (fillProgress == null || fillProgress.progressSlider == null)
            return false;

        Slider s = fillProgress.progressSlider;
        // FillProgress 的 maxValue = totalContribution * winThreshold
        // 进度达到 maxValue 即视为过线
        return s.value >= s.maxValue - 0.001f;
    }

    // ============================================================
    //  辅助：获取当前在 FillArea 内的素材名称列表
    // ============================================================
    List<string> GetNamesInPlate()
    {
        List<string> names = new List<string>();
        DragDessert[] all = FindObjectsOfType<DragDessert>();
        foreach (var d in all)
        {
            if (d.IsInsideFillArea)
                names.Add(d.dessertName);
        }
        return names;
    }

    // ============================================================
    //  辅助：统计指定素材在盘子中的数量
    // ============================================================
    int CountInPlate(string name)
    {
        int count = 0;
        DragDessert[] all = FindObjectsOfType<DragDessert>();
        foreach (var d in all)
        {
            if (d.IsInsideFillArea && d.dessertName == name)
                count++;
        }
        return count;
    }

    // ============================================================
    //  提交成功
    // ============================================================
    void OnSuccess()
    {
        Debug.Log("[PartC] 提交成功！");

        if (successPanel != null)
            successPanel.SetActive(true);

        // 根据当前场景跳转到下一关
        string current = SceneManager.GetActiveScene().name;
        string next = GetNextSceneName(current);

        if (!string.IsNullOrEmpty(next))
        {
            // 如果有成功面板就延迟1.5秒再跳，让玩家看到
            if (successPanel != null)
                Invoke(nameof(LoadNextScene), 1.5f);
            else
                LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        string current = SceneManager.GetActiveScene().name;
        string next = GetNextSceneName(current);
        if (!string.IsNullOrEmpty(next))
            SceneManager.LoadScene(next);
    }

    string GetNextSceneName(string current)
    {
        switch (current)
        {
            case "Start":          return "SampleScene";
            case "SampleScene":    return "SampleScene 1";
            case "SampleScene 1":  return "SampleScene 2";
            case "SampleScene 2":  return "Start";   // 最后一关通关后返回主界面
            default:               return "";
        }
    }
}
