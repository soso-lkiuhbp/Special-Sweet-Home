using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;          // 引入DOTween的命名空间[reference:1]

public class FillProgress : MonoBehaviour
{
    public Slider progressSlider;

    [Header("胜利阈值")]
    public float winThreshold = 0.8f;

    [Header("DOTween动画设置")]
    public float tweenDuration = 0.5f;    // 动画持续时间，秒

    // 不需要currentRealProgress和currentDisplayProgress了
    private float maxProgressNeeded = 0f;

    void Start()
    {
        RecalculateMaxProgress();
    }

    public void RecalculateMaxProgress()
    {
        // 计算所有甜品总贡献值
        DragDessert[] allDesserts = FindObjectsOfType<DragDessert>();
        float totalContribution = 0f;
        foreach (var dessert in allDesserts)
            totalContribution += dessert.contribution;

        maxProgressNeeded = totalContribution * winThreshold;

        // 设置进度条的最大值
        if (progressSlider != null)
        {
            progressSlider.maxValue = maxProgressNeeded;
        }
    }

    // 核心修改：增加进度
    public void AddProgress(float amount)
    {
        if (progressSlider == null) return;

        // 获取进度条滑块当前值，加上增量后，限制在最大值内
        float targetValue = Mathf.Min(progressSlider.value + amount, maxProgressNeeded);

        // 使用DOValue方法进行平滑过渡
        progressSlider.DOValue(targetValue, tweenDuration)
                     .SetEase(Ease.OutQuad)  // 设置缓动曲线，让动画结束得更柔和[reference:2]
                     .OnComplete(() => {     // 动画完成后的回调
                         if (progressSlider.value >= maxProgressNeeded - 0.001f)
                         {
                             Debug.Log("填满区域！胜利！");
                         }
                     });
    }

    // 核心修改：减少进度
    public void SubtractProgress(float amount)
    {
        if (progressSlider == null) return;

        // 计算目标值
        float targetValue = Mathf.Max(progressSlider.value - amount, 0f);

        // 用同样的方式平滑减少
        progressSlider.DOValue(targetValue, tweenDuration)
                     .SetEase(Ease.OutQuad);
    }

    // 如果需要立即更新进度（不带动画），可以保留这个方法。例如重置游戏时。
    public void SetProgressImmediately(float value)
    {
        if (progressSlider != null)
        {
            // 直接设置Slider的值，不做动画
            progressSlider.value = value;
            // 如果之前有未完成的动画，需要终止它
            progressSlider.DOKill();
        }
    }
}