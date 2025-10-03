

using UnityEngine;
using UnityEngine.UI;

public class StartPanel : WindowBase
{
    public Button startButton;
    public Button continueButton;
    public Button exitButton;
    public Button settingButton;
    public override void OnShow(params object[] args)
    {
        base.OnShow(args);
        // startButton.onClick.AddListener(OnClickText);
    }

    // void OnClickText()
    // {
    //     Debug.Log("OnClickText");
    //     this.GetModule<UIModule>().CloseUI("GMPanel");
    // }
}
