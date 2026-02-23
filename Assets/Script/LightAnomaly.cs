using UnityEngine;
using System.Collections;

public class LightAnomaly : BaseAnomaly
{
    public Light[] corridorLights;
    public float blackoutDuration = 2f;
    public AudioSource blackoutAudio;     // 灯故障持续声
    public AudioSource breakerAudio;      // 电闸咚的一声

    private bool triggered = false;

    public override void ActivateAnomaly()
    {
        triggered = true;
    }

    public override void DeactivateAnomaly()
    {
        triggered = false;
        StopAllCoroutines();
        foreach (Light light in corridorLights)
        {
            light.enabled = true;
        }
        if (blackoutAudio != null)
            blackoutAudio.Stop();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("BlackoutTrigger hit by: " + other.name + " triggered: " + triggered);
        if (!triggered) return;
        if (!other.CompareTag("Player")) return;

        StartCoroutine(BlackoutSequence());
    }

    IEnumerator BlackoutSequence()
    {
    // 电闸声 "咚"
    if (breakerAudio != null)
        breakerAudio.Play();

    // 关掉所有灯
    foreach (Light light in corridorLights)
    {
        light.enabled = false;
    }

    // 播放持续故障声
    if (blackoutAudio != null)
        blackoutAudio.Play();

    // 黑暗中等待
    yield return new WaitForSeconds(blackoutDuration);

    // 灯重新打开（没有声音）
    foreach (Light light in corridorLights)
    {
        light.enabled = true;
    }

    if (blackoutAudio != null)
        blackoutAudio.Stop();
    }
}