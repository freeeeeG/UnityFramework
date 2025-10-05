using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityFramework.Core.Modules;

public class WindowBase : MonoBehaviour
{
    public UIInfo uiInfo;
    public CanvasGroup canvasGroup;
    List<Tweener> tweeners = new List<Tweener>();
    public string uiName
    {
        get { return uiInfo.uiName; }
    }

    void Awake()
    {
        OnAwake();
    }

    void OnDestroy() { }

    public void Show(params object[] args)
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 0;
        ClearAllTweeners();
        OnShow(args);
        PlayShowAnimation();
    }

    public virtual void OnShow(params object[] args) { }

    public void PlayShowAnimation()
    {
        var t = ShowAnimation();
        tweeners.Add(t);
        t.OnComplete(() =>
        {
            tweeners.Remove(t);
        });
    }

    protected virtual Tweener ShowAnimation()
    {
        var t = canvasGroup.DOFade(1, 0.5f);
        return t;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void UnHide()
    {
        gameObject.SetActive(true);
    }

    public void Close(bool isDestroy)
    {
        Debug.Log($"[{uiName}] Close");
        ClearAllTweeners();
        OnClose();
        PlayCloseAnimation(isDestroy);
    }

    public virtual void OnClose() { }

    private void PlayCloseAnimation(bool isDestroy)
    {
        Debug.Log($"[{uiName}] PlayCloseAnimation");
        var t = CloseAnimation();
        tweeners.Add(t);
        t.OnComplete(() =>
        {
            tweeners.Remove(t);
            CloseOver();
            if (isDestroy)
            {
                GameObject.Destroy(gameObject);
            }
            else
            {
                Debug.Log($"[{uiName}] Destroy");
                this.GetModule<UIModule>().AddCloseUI(uiName, gameObject);
                gameObject.SetActive(false);
            }
        });
    }

    protected virtual Tweener CloseAnimation()
    {
        var t = canvasGroup.DOFade(0, 0.5f);
        return t;
    }

    public void CloseOver()
    {
        this.GetModule<UIModule>().FromClosingToCloseUI(uiName);
    }

    public virtual void OnAwake() { }

    public void SetUIInfo(UIInfo uiInfo)
    {
        this.uiInfo = uiInfo;
    }

    public void ClearAllTweeners()
    {
        foreach (var tweener in tweeners)
        {
            tweener.Kill();
        }
        tweeners.Clear();
    }

    public void CloseMySelf()
    {
        this.GetModule<UIModule>().CloseUI(uiName);
    }
}
