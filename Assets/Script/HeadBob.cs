using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public float bobSpeed = 8f;
    public float bobAmount = 0.04f;

    private float defaultYPos;
    private float timer = 0f;

    void Start()
    {
        defaultYPos = transform.localPosition.y;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            timer += Time.deltaTime * bobSpeed;
            float newY = defaultYPos + Mathf.Sin(timer) * bobAmount;
            transform.localPosition = new Vector3(
                transform.localPosition.x,
                newY,
                transform.localPosition.z
            );
        }
        else
        {
            timer = 0f;
            float newY = Mathf.Lerp(transform.localPosition.y, defaultYPos, Time.deltaTime * 5f);
            transform.localPosition = new Vector3(
                transform.localPosition.x,
                newY,
                transform.localPosition.z
            );
        }
    }
}