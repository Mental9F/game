using UnityEngine;

public abstract class BaseAnomaly : MonoBehaviour
{
    // 激活异常
    public abstract void ActivateAnomaly();
    
    // 重置异常
    public abstract void DeactivateAnomaly();
}
