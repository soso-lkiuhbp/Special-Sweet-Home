using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// BGMManager — 全局背景音乐管理器
/// 自动在游戏启动时播放"轻快bgm"，点击 Button_Voice 切换暂停/播放
/// 
/// 使用方式：将此脚本放到 Assets/Scripts/ 下，
/// 在任意场景中创建一个空 GameObject，挂上此脚本即可。
/// （建议放在初始场景 SampleScene 中，设置为 DontDestroyOnLoad）
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    private static BGMManager _instance;

    [Tooltip("BGM 音频片段（拖入 轻快bgm.mp3）")]
    public AudioClip bgmClip;

    private AudioSource _audioSource;
    private bool _isPlaying = true;

    void Awake()
    {
        // 单例模式：确保只有一个 BGMManager 实例
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);  // 跨场景不销毁

        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = bgmClip;
        _audioSource.loop = true;
        _audioSource.playOnAwake = false;
        _audioSource.volume = 1.0f;
    }

    void Start()
    {
        // 开始播放 BGM
        _audioSource.Play();
        _isPlaying = true;

        // 延迟一帧绑定按钮（等待场景加载完成）
        Invoke("BindVoiceButton", 0.1f);
    }

    void BindVoiceButton()
    {
        // 自动查找场景中的 Button_Voice 按钮
        GameObject voiceBtn = GameObject.Find("Button_Voice");
        if (voiceBtn != null)
        {
            UnityEngine.UI.Button btn = voiceBtn.GetComponent<UnityEngine.UI.Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(ToggleBGM);
                Debug.Log("[BGMManager] 已绑定 Button_Voice 按钮");
            }
        }
        else
        {
            Debug.LogWarning("[BGMManager] 未找到 Button_Voice 按钮，将在下一帧重试");
            Invoke("BindVoiceButton", 0.5f);
        }
    }

    /// <summary>切换 BGM 播放/暂停状态</summary>
    public void ToggleBGM()
    {
        if (_audioSource == null) return;

        if (_isPlaying)
        {
            _audioSource.Pause();
            _isPlaying = false;
            Debug.Log("[BGMManager] BGM 已暂停");
        }
        else
        {
            _audioSource.Play();
            _isPlaying = true;
            Debug.Log("[BGMManager] BGM 已恢复播放");
        }
    }

    // 当场景加载时重新绑定按钮（因为按钮可能在每个场景都有）
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Invoke("BindVoiceButton", 0.1f);
    }
}
