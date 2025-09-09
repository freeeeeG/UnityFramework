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

    public Dictionary<UILayer, GameObject> UILayerObjects = new Dictionary<UILayer, GameObject>();

    public override void Initialize()
    {
        UILayerRoot = GameObject.Find("UILayerRoot");
        UILayerObjects[UILayer.Background] = UILayerRoot.transform.Find("Background").gameObject;
        UILayerObjects[UILayer.Middle] = UILayerRoot.transform.Find("Middle").gameObject;
        UILayerObjects[UILayer.Foreground] = UILayerRoot.transform.Find("Foreground").gameObject;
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
        GameObject ui = null;
        if (uiInfo != null)
        {
            if (uiInfo.uiLayer == UILayer.Background)
            {
                var backgroundGameObject = UILayerObjects[UILayer.Background];
                ui = GameObject.Instantiate(uiInfo.uiPrefab, backgroundGameObject.transform);
            }
            else if (uiInfo.uiLayer == UILayer.Middle)
            {
                var middleGameObject = UILayerObjects[UILayer.Middle];
                ui = GameObject.Instantiate(uiInfo.uiPrefab, middleGameObject.transform);
            }
            else if (uiInfo.uiLayer == UILayer.Foreground)
            {
                var foregroundGameObject = UILayerObjects[UILayer.Foreground];
                ui = GameObject.Instantiate(uiInfo.uiPrefab, foregroundGameObject.transform);
            }
        }
        if (ui != null)
        {
            ui.GetComponent<WindowBase>()?.SetUIInfo(uiInfo);
        }
    }

    public void CloseUI(string uiName, bool isDestroy = false)
    {
        var ui = GameObject.Find(uiName);
        if (ui != null)
        {
            if (isDestroy)
            {
                GameObject.Destroy(ui);
            }
            else
            {
                ui.GetComponent<WindowBase>()?.Hide();
            }
        }
    }

    public override void Destroy()
    {
        Debug.Log($"[{ModuleName}] UI system test destroyed");
    }
}
