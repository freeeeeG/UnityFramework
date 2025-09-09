using UnityEngine;

public class WindowBase : MonoBehaviour
{
    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        OnShow();
    }

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        OnAwake();
    }

    /// <summary>
    /// OnDestroy is called when the script instance is being destroyed.
    /// </summary>
    void OnDestroy()
    {
        OnClose();
    }

    public virtual void OnShow() { }

    public virtual void OnHide() { }

    public virtual void OnClose() { }

    public virtual void OnDisable() { }

    public virtual void OnAwake() { }
}
