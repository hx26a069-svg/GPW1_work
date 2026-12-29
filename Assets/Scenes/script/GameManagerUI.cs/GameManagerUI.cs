using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerUI : MonoBehaviour
{
    public static GameManagerUI Instance { get; private set; }

    [Header("タイマー設定（カウントアップ）")]
    public TMP_Text timerText;

    [Header("ゲームオーバー／クリアUI")]
    public GameObject gameOverPanel;
    public TMP_Text resultText;

    [Header("捕獲・クリア時に止める対象")]
    public GameObject playerRoot;
    public Behaviour[] disableOnGameOver;

    [Header("シーン遷移")]
    public string titleSceneName = "TitleScene";

    private float elapsedTime;
    private bool isGameOver;
    private bool isTimerRunning;

    public float ElapsedTime => elapsedTime;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        elapsedTime = 0f;
        isGameOver = false;
        isTimerRunning = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        UpdateTimerUI();
    }

    void Update()
    {
        if (isGameOver || !isTimerRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    public void StartCountdownTimer()
    {
        if (isGameOver) return;
        isTimerRunning = true;
    }

    public void OnGoalReached()
    {
        if (isGameOver) return;
        isTimerRunning = false;

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayClearBGM();
        }

        GameOver($"CLEAR! {elapsedTime:0.0}s");
    }

    public void OnPlayerCaught()
    {
        if (isGameOver) return;
        isTimerRunning = false;
        GameOver($"GAME OVER! CAUGHT ({elapsedTime:0.0}s)");
    }

    private void GameOver(string message)
    {
        isGameOver = true;
        isTimerRunning = false;

        if (disableOnGameOver != null)
        {
            foreach (Behaviour component in disableOnGameOver)
            {
                if (component != null)
                {
                    component.enabled = false;
                }
            }
        }

        if (playerRoot != null)
        {
            foreach (Behaviour component in playerRoot.GetComponentsInChildren<Behaviour>())
            {
                string typeName = component.GetType().Name;
                if (typeName == "StarterAssetsInputs" ||
                    typeName == "PlayerInput" ||
                    typeName == "ThirdPersonController")
                {
                    component.enabled = false;
                }
            }
        }

        if (resultText != null)
        {
            resultText.text = message;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(titleSceneName);
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"TIME: {elapsedTime:0.0}s";
        }
    }
}