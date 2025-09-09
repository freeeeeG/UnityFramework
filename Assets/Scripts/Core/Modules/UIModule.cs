using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityFramework.Core.Modules;

public class UIModuleTest : DefaultModule
{
    public override string ModuleName => "UIModuleTest";
    public override int Priority => 2;
    public override string[] Tags => new string[] { "ui", "core", "essential", "test" };

    public List<UIInfo> uiInfos = new List<UIInfo>();
    public GameObject UILayerRoot;

    public override void Initialize()
    {
        UILayerRoot = GameObject.Find("UILayerRoot");
        Debug.Log($"[{ModuleName}] UI system test initialized");
        uiInfos = Resources.LoadAll<UIInfo>("UIInfo").ToList();
        OpenDefaultUI();
    }


    public void OpenDefaultUI()
    {
        foreach (var uiInfo in uiInfos)
        {
            if (uiInfo.uiType == UIType.Default)
            {
                OpenUI(uiInfo.uiName);
            }
        }
    }
    public void OpenUI(string uiName)
    {
        var uiInfo = uiInfos.Find(ui => ui.uiName == uiName);
        if (uiInfo != null)
        {
            if (uiInfo.uiLayer == UILayer.Background)
            {
                var backgroundGameObject = UILayerRoot.transform.Find("Background");
                var ui = GameObject.Instantiate(uiInfo.uiPrefab, backgroundGameObject.transform);
            }
            else if (uiInfo.uiLayer == UILayer.Middle)
            {
                var middleGameObject = UILayerRoot.transform.Find("Middle");
                var ui = GameObject.Instantiate(uiInfo.uiPrefab, middleGameObject.transform);
            }
            else if (uiInfo.uiLayer == UILayer.Foreground)
            {
                var foregroundGameObject = UILayerRoot.transform.Find("Foreground");
                var ui = GameObject.Instantiate(uiInfo.uiPrefab, foregroundGameObject.transform);
            }
        }
    }



    public override void Destroy()
    {
        Debug.Log($"[{ModuleName}] UI system test destroyed");
    }
}
