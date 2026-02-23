using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    public Transform player;
    public Vector3 respawnPosition = new Vector3(0, 1, -28);

    [Header("UI")]
    public TextMeshProUGUI progressText;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float anomalyChance = 0.5f;
    public float teleportCooldown = 1.5f;  // 传送后冷却时间

    [Header("Anomalies - drag in order")]
    public BaseAnomaly[] levels;

    private int currentLevel = 0;
    private bool anomalyActive = false;
    private bool canTrigger = true;  // 冷却控制

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SetupLevel();
    }

    public void PlayerReachedFront()
    {
        if (!canTrigger) return;

        if (currentLevel == 0)
        {
            currentLevel++;
            TeleportPlayer();
            SetupLevel();
            return;
        }

        if (anomalyActive)
        {
            currentLevel++;
            if (currentLevel > levels.Length)
            {
                WinGame();
                return;
            }
        }
        else
        {
            PlayerDeath();
            return;
        }

        TeleportPlayer();
        SetupLevel();
    }

    public void PlayerReachedBack()
    {
        if (!canTrigger) return;

        if (currentLevel == 0)
        {
            TeleportPlayer();
            return;
        }

        if (!anomalyActive)
        {
            currentLevel++;
            if (currentLevel > levels.Length)
            {
                WinGame();
                return;
            }
        }
        else
        {
            PlayerDeath();
            return;
        }

        TeleportPlayer();
        SetupLevel();
    }

    public void PlayerDeath()
    {
        currentLevel = 0;
        TeleportPlayer();
        SetupLevel();
    }

    void SetupLevel()
    {
        foreach (BaseAnomaly anomaly in levels)
        {
            anomaly.DeactivateAnomaly();
        }

        if (currentLevel == 0)
        {
            anomalyActive = false;
            UpdateUI();
            return;
        }

        anomalyActive = Random.value < anomalyChance;

        int levelIndex = currentLevel - 1;

        if (anomalyActive && levelIndex < levels.Length)
        {
            levels[levelIndex].ActivateAnomaly();
        }

        UpdateUI();
    }

    void TeleportPlayer()
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = respawnPosition;
        player.rotation = Quaternion.Euler(0, 0, 0);
        cc.enabled = true;

        // 开始冷却
        canTrigger = false;
        Invoke("ResetCooldown", teleportCooldown);
    }

    void ResetCooldown()
    {
        canTrigger = true;
    }

    void UpdateUI()
    {
        if (progressText != null)
            progressText.text = "Exit: " + currentLevel + " / " + (levels.Length + 1);
    }

    void WinGame()
    {
        progressText.text = "You escaped.";
    }
}