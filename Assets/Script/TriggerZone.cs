using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public bool isFront = true;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (isFront)
            GameManager.Instance.PlayerReachedFront();
        else
            GameManager.Instance.PlayerReachedBack();
    }
}