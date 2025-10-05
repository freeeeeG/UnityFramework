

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
        startButton.onClick.AddListener(OnClickStartButton);
        continueButton.onClick.AddListener(OnClickContinueButton);
        exitButton.onClick.AddListener(OnClickExitButton);
        settingButton.onClick.AddListener(OnClickSettingButton);
    }

    void OnClickStartButton()
    {
        Debug.Log("OnClickStartButton");
        // this.GetModule<UIModule>().CloseUI("StartPanel");
        // this.GetModule<UIModule>().OpenUI("GMPanel");
    }
    void OnClickContinueButton()
    {
        Debug.Log("OnClickContinueButton");
        // this.GetModule<UIModule>().CloseUI("StartPanel");
        // this.GetModule<UIModule>().OpenUI("GMPanel");
    }
    void OnClickSettingButton()
    {
        this.GetModule<UIModule>().OpenUI("SettingPanel");
    }
    void OnClickExitButton()
    {
        Debug.Log("OnClickExitButton");
        Application.Quit();
    }
}
