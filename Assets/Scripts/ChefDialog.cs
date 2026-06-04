using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// 厨师长失败弹窗 — 显示提示文字，3 秒后 DOTween 淡出消失。
///
/// 挂载位置：ChefDialog（空 GameObject），其下挂 DialogBg + MessageText
/// </summary>
public class ChefDialog : MonoBehaviour
{
    [Header("UI 引用")]
    [Tooltip("对话框整体根节点（含 Image + Text 的 Panel）")]
    [SerializeField] private GameObject dialogRoot;

    [Tooltip("显示失败原因的 Text 组件")]
    [SerializeField] private Text messageText;

    [Header("显示设置")]
    [Tooltip("显示持续时间（秒），到期后淡出")]
    [SerializeField] private float displayDuration = 3f;
    [Tooltip("淡出动画时长（秒）")]
    [SerializeField] private float fadeDuration = 0.4f;

    private CanvasGroup _cg;
    private Coroutine _hideCoroutine;

    void Awake()
    {
        // 自动给根节点加 CanvasGroup（用于 DOTween 淡出）
        if (dialogRoot != null)
        {
            _cg = dialogRoot.GetComponent<CanvasGroup>();
            if (_cg == null) _cg = dialogRoot.AddComponent<CanvasGroup>();
        }
        HideImmediate();
    }

    /// <summary>
    /// 显示失败提示，若之前已在显示则重置计时。
    /// </summary>
    public void Show(string message)
    {
        if (dialogRoot == null) return;

        // 写入文字
        if (messageText != null)
            messageText.text = message;

        // 显示
        dialogRoot.SetActive(true);
        if (_cg != null)
        {
            _cg.DOKill();
            _cg.alpha = 1f;
        }

        // 重新计时隐藏
        if (_hideCoroutine != null) StopCoroutine(_hideCoroutine);
        _hideCoroutine = StartCoroutine(AutoHide());
    }

    /// <summary>立即隐藏（重置关卡时调用）</summary>
    public void HideImmediate()
    {
        if (_hideCoroutine != null) StopCoroutine(_hideCoroutine);
        if (_cg != null) _cg.DOKill();
        if (dialogRoot != null) dialogRoot.SetActive(false);
    }

    private IEnumerator AutoHide()
    {
        yield return new WaitForSeconds(displayDuration);

        if (_cg != null)
        {
            yield return _cg.DOFade(0f, fadeDuration)
                             .SetEase(Ease.OutQuad)
                             .WaitForCompletion();
        }

        dialogRoot.SetActive(false);
    }
}
