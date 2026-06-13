using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// 厨师长失败弹窗 — 根据不同失败原因显示对应的图片背景 + 文字。
///
/// 挂载位置：ChefDialog（空 GameObject），其下挂两组 DialogBg + MessageText：
///   - notFinishDialog + notFinishText  → 进度未满（"提交失败"通用图）
///   - wrongItemsDialog + wrongItemsText → 禁用素材 / 数量不对（图不同）
///
/// 调用方：SubmitManager.OnSubmitClicked()
///   chefDialog.Show(ChefDialog.DialogKind.NotFinish,    "未完成,再放几个甜品吧");
///   chefDialog.Show(ChefDialog.DialogKind.WrongItems,  "不能包含卷心筒");
/// </summary>
public class ChefDialog : MonoBehaviour
{
    public enum DialogKind
    {
        NotFinish,    // 进度条未满 — 显示 dialogRoot_NotFinish 这张图
        WrongItems,   // 进度满但内容错（禁用/数量不对）— 显示 dialogRoot_WrongItems
    }

    [Header("UI 引用 — 进度未满（图片 + 文字）")]
    [Tooltip("进度未满时显示的对话框图片根节点")]
    [SerializeField] private GameObject notFinishDialog;
    [Tooltip("进度未满时显示的提示 Text")]
    [SerializeField] private Text notFinishText;

    [Header("UI 引用 — 内容错误（图片 + 文字）")]
    [Tooltip("内容错误时显示的对话框图片根节点（关卡2禁用/关卡3数量不对）")]
    [SerializeField] private GameObject wrongItemsDialog;
    [Tooltip("内容错误时显示的提示 Text")]
    [SerializeField] private Text wrongItemsText;

    [Header("显示设置")]
    [Tooltip("显示持续时间（秒），到期后淡出")]
    [SerializeField] private float displayDuration = 3f;
    [Tooltip("淡出动画时长（秒）")]
    [SerializeField] private float fadeDuration = 0.4f;

    private CanvasGroup _notFinishCg;
    private CanvasGroup _wrongItemsCg;
    private Coroutine _hideCoroutine;

    void Awake()
    {
        // 自动给两个 dialog 根节点加 CanvasGroup（用于 DOTween 淡出）
        _notFinishCg   = EnsureCanvasGroup(notFinishDialog);
        _wrongItemsCg  = EnsureCanvasGroup(wrongItemsDialog);

        HideImmediate();
    }

    private static CanvasGroup EnsureCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    /// <summary>
    /// 显示对应类型的失败提示；会自动隐藏另一个类型的弹窗。
    /// </summary>
    public void Show(DialogKind kind, string message)
    {
        switch (kind)
        {
            case DialogKind.NotFinish:
                ShowOne(notFinishDialog, _notFinishCg, notFinishText, message,
                        wrongItemsDialog, _wrongItemsCg);
                break;
            case DialogKind.WrongItems:
                ShowOne(wrongItemsDialog, _wrongItemsCg, wrongItemsText, message,
                        notFinishDialog, _notFinishCg);
                break;
        }
    }

    private void ShowOne(GameObject showRoot, CanvasGroup showCg, Text showText, string msg,
                         GameObject hideRoot, CanvasGroup hideCg)
    {
        // 1) 隐藏另一个
        if (hideRoot != null) hideRoot.SetActive(false);
        if (hideCg != null) hideCg.DOKill();

        // 2) 显示当前
        if (showRoot == null) return;
        if (showText != null) showText.text = msg;

        showRoot.SetActive(true);
        if (showCg != null)
        {
            showCg.DOKill();
            showCg.alpha = 1f;
        }

        // 3) 重新计时隐藏
        if (_hideCoroutine != null) StopCoroutine(_hideCoroutine);
        _hideCoroutine = StartCoroutine(AutoHide(showRoot, showCg));
    }

    /// <summary>立即隐藏两个弹窗（重置关卡时调用）</summary>
    public void HideImmediate()
    {
        if (_hideCoroutine != null) StopCoroutine(_hideCoroutine);
        if (_notFinishCg  != null) _notFinishCg.DOKill();
        if (_wrongItemsCg != null) _wrongItemsCg.DOKill();
        if (notFinishDialog  != null) notFinishDialog.SetActive(false);
        if (wrongItemsDialog != null) wrongItemsDialog.SetActive(false);
    }

    private IEnumerator AutoHide(GameObject root, CanvasGroup cg)
    {
        yield return new WaitForSeconds(displayDuration);

        if (cg != null)
        {
            yield return cg.DOFade(0f, fadeDuration)
                          .SetEase(Ease.OutQuad)
                          .WaitForCompletion();
        }

        root.SetActive(false);
    }
}
