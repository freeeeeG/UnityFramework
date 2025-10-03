using UnityEngine;
using UnityEngine.UI;

public class GMPanel : WindowBase
{
    public Button text;

    public override void OnShow(params object[] args)
    {
        base.OnShow(args);
        text.onClick.AddListener(OnClickText);
    }

    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnAwake()
    {
        base.OnAwake();
    }

    void OnClickText()
    {
        Debug.Log("OnClickText");
        this.GetModule<UIModule>().CloseUI("GMPanel");
    }
}


