using UnityEngine;

public class MannequinChaseAnomaly : BaseAnomaly
{
    public GameObject normalMannequin;
    public GameObject creepyMannequin;
    public Transform player;
    public Camera playerCamera;
    public float chaseSpeed = 3f;

    [Header("Visibility Settings")]
    public float viewAngle = 45f;
    public float maxDistance = 30f;

    [Header("Kill Settings")]
    public float killDistance = 1.5f;

    [Header("Audio")]
    public AudioSource creakAudio;

    private bool isChasing = false;
    private Vector3 creepyStartPos;
    private Quaternion creepyStartRot;

    void Start()
    {
        if (creepyMannequin != null)
        {
            creepyStartPos = creepyMannequin.transform.position;
            creepyStartRot = creepyMannequin.transform.rotation;
            creepyMannequin.SetActive(false);
        }

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
    if (!isChasing || creepyMannequin == null) return;

    float distanceToPlayer = Vector3.Distance(creepyMannequin.transform.position, player.position);
    if (distanceToPlayer < killDistance)
    {
        GameManager.Instance.PlayerDeath();
        return;
    }

    if (!IsBeingLookedAt())
    {
        // 没看它 → 移动 + 播放声音
        Vector3 direction = (player.position - creepyMannequin.transform.position).normalized;
        direction.y = 0;
        creepyMannequin.transform.position += direction * chaseSpeed * Time.deltaTime;

        creepyMannequin.transform.LookAt(new Vector3(
            player.position.x,
            creepyMannequin.transform.position.y,
            player.position.z
        ));

        if (creakAudio != null && !creakAudio.isPlaying)
            creakAudio.Play();
    }
    else
    {
        // 看着它 → 停止声音
        if (creakAudio != null && creakAudio.isPlaying)
            creakAudio.Pause();
    }
}

    bool IsBeingLookedAt()
    {
        if (playerCamera == null) return false;

        Vector3 directionToMannequin = (creepyMannequin.transform.position - playerCamera.transform.position).normalized;
        float angle = Vector3.Angle(playerCamera.transform.forward, directionToMannequin);
        float distance = Vector3.Distance(playerCamera.transform.position, creepyMannequin.transform.position);

        return angle < viewAngle && distance < maxDistance;
    }

    public override void ActivateAnomaly()
    {
        if (normalMannequin != null)
            normalMannequin.SetActive(false);
        if (creepyMannequin != null)
        {
            creepyMannequin.SetActive(true);
            isChasing = true;
        }
        if (creakAudio != null)
            creakAudio.Play();
    }

    public override void DeactivateAnomaly()
    {
        isChasing = false;
        if (creakAudio != null)
            creakAudio.Stop();
        if (normalMannequin != null)
            normalMannequin.SetActive(true);
        if (creepyMannequin != null)
        {
            creepyMannequin.SetActive(false);
            creepyMannequin.transform.position = creepyStartPos;
            creepyMannequin.transform.rotation = creepyStartRot;
        }
    }
}