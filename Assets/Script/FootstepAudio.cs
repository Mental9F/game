using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
    public AudioClip walkClip;
    public AudioClip runClip;
    public AudioSource footstepSource;

    public float walkStepInterval = 0.5f;
    public float runStepInterval = 0.3f;

    private float stepTimer = 0f;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        if (isMoving)
        {
            stepTimer += Time.deltaTime;

            float interval = isRunning ? runStepInterval : walkStepInterval;

            if (stepTimer >= interval)
            {
                stepTimer = 0f;
                footstepSource.clip = isRunning ? runClip : walkClip;
                footstepSource.Play();
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }
}