using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIButtonSound — 给按钮挂上此脚本，
/// 点击时自动播放 SoundManager 中的按钮音效。
/// 
/// 使用方式：
///   1. 给需要音效的按钮挂上此脚本
///   2. 无需其他设置，自动绑定 onClick 事件
///   3. Button_Voice 除外（由 SoundManager 统一处理，无需挂此脚本）
/// </summary>
[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    void Start()
    {
        // Button_Voice 由 SoundManager 统一处理，不重复绑定
        if (gameObject.name == "Button_Voice")
            return;

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(SoundManager.PlayButtonSound);
        }
    }
}
