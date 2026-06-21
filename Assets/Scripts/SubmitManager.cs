using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class SubmitManager : MonoBehaviour
{
    public enum LevelType { Level1_Basic, Level2_Forbidden, Level3_Count }

    [Header("关卡设置")]
    public LevelType currentLevel = LevelType.Level1_Basic;

    [Header("关卡2 — 禁用素材")]
    public List<string> forbiddenNames = new List<string>();

    [Header("关卡3 — 数量要求")]
    public string requiredName = "";
    public int requiredCount = 3;

    [Header("提示文案")]
    [TextArea(1, 3)] public string msgNotFinish = "未完成,再放几个甜品吧!";
    [TextArea(1, 3)] public string msgForbidden = "未完成:不能包含 {forbidden}";
    [TextArea(1, 3)] public string msgCountShort = "未完成:需要 {required} 个 {name},当前只有 {current} 个";

    [Header("引用")]
    public FillProgress fillProgress;
    public ChefDialog chefDialog;
    public GameObject successPanel;
    public SettlementPanel settlementPanel;

    private Button _btn;

    void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(OnSubmitClicked);
    }

    void Update()
    {
        if (fillProgress != null && fillProgress.progressSlider != null)
        {
            bool passed = IsProgressPassed();
            Color c = _btn.image != null ? _btn.image.color : Color.white;
            c.a = passed ? 1f : 0.45f;
            if (_btn.image != null) _btn.image.color = c;
        }
    }

    void OnSubmitClicked()
    {
        if (!IsProgressPassed())
        {
            SoundManager.PlaySubmitFailSound();
            chefDialog?.Show(ChefDialog.DialogKind.NotFinish, msgNotFinish);
            return;
        }

        if (currentLevel == LevelType.Level2_Forbidden)
        {
            List<string> inPlate = GetNamesInPlate();
            foreach (string forbidden in forbiddenNames)
            {
                if (inPlate.Contains(forbidden))
                {
                    SoundManager.PlaySubmitFailSound();
                    string msg = msgForbidden.Replace("{forbidden}", forbidden);
                    chefDialog?.Show(ChefDialog.DialogKind.WrongItems, msg);
                    return;
                }
            }
        }

        if (currentLevel == LevelType.Level3_Count)
        {
            int count = CountInPlate(requiredName);
            if (count < requiredCount)
            {
                SoundManager.PlaySubmitFailSound();
                string msg = msgCountShort
                    .Replace("{required}", requiredCount.ToString())
                    .Replace("{current}", count.ToString())
                    .Replace("{name}", requiredName);
                chefDialog?.Show(ChefDialog.DialogKind.WrongItems, msg);
                return;
            }
        }

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "pass3")
        {
            SoundManager.PlayVictorySound();
        }
        else
        {
            SoundManager.PlaySubmitSuccessSound();
        }

        OnSuccess();
    }

    bool IsProgressPassed()
    {
        if (fillProgress == null || fillProgress.progressSlider == null) return false;
        Slider s = fillProgress.progressSlider;
        return s.value >= s.maxValue - 0.001f;
    }

    List<string> GetNamesInPlate()
    {
        List<string> names = new List<string>();
        DragDessert[] all = FindObjectsOfType<DragDessert>();
        foreach (var d in all)
            if (d.IsInsideFillArea) names.Add(d.dessertName);
        return names;
    }

    int CountInPlate(string name)
    {
        int count = 0;
        DragDessert[] all = FindObjectsOfType<DragDessert>();
        foreach (var d in all)
            if (d.IsInsideFillArea && d.dessertName == name) count++;
        return count;
    }

    void OnSuccess()
    {
        Debug.Log("[SubmitManager] 提交成功！");
        string current = SceneManager.GetActiveScene().name;

        // 最后一关（pass3）通关：隐藏填充区域和所有甜品，显示结算面板
        if (current == "pass3")
        {
            GameObject[] fillAreas = GameObject.FindGameObjectsWithTag("FillArea");
            foreach (var fa in fillAreas) fa.SetActive(false);

            DragDessert[] all = FindObjectsOfType<DragDessert>();
            foreach (var d in all) d.gameObject.SetActive(false);

            if (settlementPanel != null) settlementPanel.Show();
            else Debug.LogWarning("settlementPanel 未绑定！");
            return;
        }

        // 非最后一关：显示成功面板，延迟跳转下一关
        if (successPanel != null) successPanel.SetActive(true);

        string next = GetNextSceneName(current);
        if (!string.IsNullOrEmpty(next))
        {
            if (successPanel != null) Invoke(nameof(LoadNextScene), 1.5f);
            else LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        string current = SceneManager.GetActiveScene().name;
        string next = GetNextSceneName(current);
        if (!string.IsNullOrEmpty(next)) SceneManager.LoadScene(next);
    }

    string GetNextSceneName(string current)
    {
        switch (current)
        {
            case "Start": return "pass1";
            case "pass1": return "pass2";
            case "pass2": return "pass3";
            case "pass3": return "";   // 最后一关，不跳转
            default: return "";
        }
    }
}