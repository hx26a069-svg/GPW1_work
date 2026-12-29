using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("シーン名設定")]
    public string titleSceneName = "TitleScene";

    [Header("BGMクリップ")]
    public AudioClip titleBGM;
    public AudioClip chaseBGM;
    public AudioClip clearBGM;

    [Header("クリアBGM設定")]
    public bool loopClearBGM = false; // ファンファーレ調なら false、余韻を回すなら true

    [Header("音量設定")]
    [Range(0f, 1f)] public float volume = 0.4f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        PlayBGMForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBGMForScene(scene.name);
    }

    public void PlayBGMForScene(string sceneName)
    {
        AudioClip targetClip = (sceneName == titleSceneName) ? titleBGM : chaseBGM;
        PlayClip(targetClip, loop: true);
    }

    public void PlayClearBGM()
    {
        if (clearBGM == null) return;
        PlayClip(clearBGM, loop: loopClearBGM);
    }

    public void StopBGM()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private void PlayClip(AudioClip clip, bool loop)
    {
        if (clip == null || audioSource == null) return;

        audioSource.loop = loop;

        if (audioSource.clip == clip && audioSource.isPlaying) return;

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
    }
}