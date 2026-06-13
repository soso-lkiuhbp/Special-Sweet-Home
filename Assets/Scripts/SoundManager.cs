using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// SoundManager — 全局音效管理器（Singleton）
/// 管理 BGM + 所有音效（按钮音、提交成功/失败音）
/// 
/// 使用方式：
///   1. 将此脚本挂在任意场景的 GameObject 上（推荐放在 Start 场景）
///   2. 在 Inspector 中拖入对应音频文件
///   3. 代码中调用：SoundManager.PlayButtonSound() 等
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    private static SoundManager _instance;

    // ---- BGM ----
    [Header("BGM")]
    public AudioClip bgmClip;

    // ---- 音效 ----
    [Header("音效")]
    public AudioClip buttonSound;         // 普通按钮音
    public AudioClip submitFailSound;     // 提交失败音（猫叫2）
    public AudioClip submitSuccessSound;   // 提交成功音（关卡1、2）
    public AudioClip victorySound;         // 胜利音效（关卡3通关）

    private AudioSource _bgmSource;
    private AudioSource _sfxSource;  // 音效专用 AudioSource
    private bool _bgmPlaying = true;

    // ============================================================
    //  自动创建实例（第一个场景加载后，如果场景中没有则创建）
    // ============================================================
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (_instance != null) return;

        // 检查场景中是否已有 SoundManager
        SoundManager existing = FindObjectOfType<SoundManager>();
        if (existing != null)
        {
            _instance = existing;
            return;
        }

        // 自动创建
        GameObject go = new GameObject("SoundManager");
        _instance = go.AddComponent<SoundManager>();
        Debug.Log("[SoundManager] 已自动创建实例");
    }

    // ============================================================
    //  单例 + 初始化
    // ============================================================
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            // 两个实例都有音频文件：把新实例的音频文件复制到旧实例（补全缺失项），然后销毁新实例
            if (_instance.bgmClip == null && bgmClip != null)
                _instance.bgmClip = bgmClip;
            if (_instance.buttonSound == null && buttonSound != null)
                _instance.buttonSound = buttonSound;
            if (_instance.submitFailSound == null && submitFailSound != null)
                _instance.submitFailSound = submitFailSound;
            if (_instance.submitSuccessSound == null && submitSuccessSound != null)
                _instance.submitSuccessSound = submitSuccessSound;
            if (_instance.victorySound == null && victorySound != null)
                _instance.victorySound = victorySound;

            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        // 自动加载音频文件（如果字段为空）
        LoadAudioClips();

        // BGM AudioSource
        _bgmSource = GetComponent<AudioSource>();
        _bgmSource.clip = bgmClip;
        _bgmSource.loop = true;
        _bgmSource.playOnAwake = false;
        _bgmSource.volume = 1.0f;

        // 音效专用 AudioSource
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
        _sfxSource.loop = false;
        _sfxSource.volume = 1.0f;
    }

    void LoadAudioClips()
    {
        // 如果已经在 Inspector 里拖入了文件，跳过
        if (bgmClip != null && buttonSound != null && submitFailSound != null
            && submitSuccessSound != null && victorySound != null)
            return;

#if UNITY_EDITOR
        // Editor 模式：从指定路径加载
        if (bgmClip == null)
            bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/素材/音效/轻快bgm.mp3");
        if (buttonSound == null)
            buttonSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/素材/音效/普通按钮-压扁番茄音.mp3");
        if (submitFailSound == null)
            submitFailSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/素材/音效/猫叫2（提交失败）.mp3");
        if (submitSuccessSound == null)
            submitSuccessSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/素材/音效/猫叫.mp3");
        if (victorySound == null)
            victorySound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/素材/音效/胜利.mp3");
#else
        // 运行时：从 Resources 文件夹加载（需要把音频文件放到 Assets/Resources/ 里）
        if (bgmClip == null)
            bgmClip = Resources.Load<AudioClip>("轻快bgm");
        if (buttonSound == null)
            buttonSound = Resources.Load<AudioClip>("普通按钮-压扁番茄音");
        if (submitFailSound == null)
            submitFailSound = Resources.Load<AudioClip>("猫叫2（提交失败）");
        if (submitSuccessSound == null)
            submitSuccessSound = Resources.Load<AudioClip>("猫叫");
        if (victorySound == null)
            victorySound = Resources.Load<AudioClip>("胜利");
#endif
    }

    void Start()
    {
        // 自动播放 BGM
        if (bgmClip != null)
        {
            _bgmSource.Play();
            _bgmPlaying = true;
        }
        else
        {
            Debug.LogWarning("[SoundManager] bgmClip 为空，无法播放 BGM！");
        }

        // 延迟绑定按钮
        Invoke("BindVoiceButton", 0.1f);
    }

    // ============================================================
    //  BGM 控制（供 Button_Voice 调用）
    // ============================================================
    void BindVoiceButton()
    {
        GameObject voiceBtn = GameObject.Find("Button_Voice");
        if (voiceBtn != null)
        {
            UnityEngine.UI.Button btn = voiceBtn.GetComponent<UnityEngine.UI.Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(ToggleBGM);
            }
        }
        else
        {
            Invoke("BindVoiceButton", 0.5f);
        }
    }

    public void ToggleBGM()
    {
        if (_bgmSource == null) return;

        // 先播放按钮音效
        if (_sfxSource != null && buttonSound != null)
            _sfxSource.PlayOneShot(buttonSound);

        if (_bgmPlaying)
        {
            _bgmSource.Pause();
            _bgmPlaying = false;
        }
        else
        {
            _bgmSource.Play();
            _bgmPlaying = true;
        }
    }

    // ============================================================
    //  静态方法：播放音效（供其他脚本调用）
    // ============================================================
    public static void PlayButtonSound()
    {
        if (_instance == null || _instance.buttonSound == null) return;
        _instance._sfxSource.PlayOneShot(_instance.buttonSound);
    }

    public static void PlaySubmitFailSound()
    {
        if (_instance == null || _instance.submitFailSound == null) return;
        _instance._sfxSource.PlayOneShot(_instance.submitFailSound, 2f);
    }

    public static void PlaySubmitSuccessSound()
    {
        if (_instance == null || _instance.submitSuccessSound == null) return;
        _instance._sfxSource.PlayOneShot(_instance.submitSuccessSound, 6f);
    }

    public static void PlayVictorySound()
    {
        if (_instance == null || _instance.victorySound == null) return;
        _instance._sfxSource.PlayOneShot(_instance.victorySound, 6f);
    }

    // 跨场景重新绑定按钮
    void OnEnable()  { UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded; }
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        Invoke("BindVoiceButton", 0.1f);
    }
}
