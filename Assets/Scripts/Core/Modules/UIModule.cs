using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityFramework.Core.Modules;

public class UIModule : DefaultModule
{
    public override string ModuleName => "UIModule";
    public override int Priority => 2;
    public override string[] Tags => new string[] { "ui", "core", "essential", "test" };

    public List<UIInfo> uiInfos = new List<UIInfo>();
    public GameObject UILayerRoot;

    public Dictionary<string, GameObject> ActiveUIs = new Dictionary<string, GameObject>();

    public Dictionary<string, GameObject> ClosingUIs = new Dictionary<string, GameObject>();
    public Dictionary<string, GameObject> CloseUIs = new Dictionary<string, GameObject>();

    public Dictionary<UILayer, GameObject> UILayerObjects = new Dictionary<UILayer, GameObject>();

    public override void Initialize()
    {
        UILayerRoot = GameObject.Find("UILayerRoot");
        UILayerObjects[UILayer.Background] = UILayerRoot.transform.Find("Background").gameObject;
        UILayerObjects[UILayer.Middle] = UILayerRoot.transform.Find("Middle").gameObject;
        UILayerObjects[UILayer.Foreground] = UILayerRoot.transform.Find("Foreground").gameObject;
        Debug.Log($"[{ModuleName}] UI system test initialized");
        uiInfos = Resources.LoadAll<UIInfo>("UIInfo").ToList();
        OpenStartUI();
    }

    public void OpenStartUI()
    {
        foreach (var uiInfo in uiInfos)
        {
            if (uiInfo.uiType == UIType.StartUI)
            {
                OpenUI(uiInfo.uiName);
            }
        }
    }

    public GameObject OpenUI(string uiName, params object[] args)
    {
        Debug.Log($"[{ModuleName}] OpenUI {uiName}");
        RemoveClosingUI(uiName);
        var uiInfo = uiInfos.Find(ui => ui.uiName == uiName);
        var ui = GetOrCreateUIInstanceByName(uiName);
        if (ui == null)
        {
            Debug.LogError($"[{ModuleName}] UI {uiName} not found");
            return null;
        }
        ui.GetComponent<WindowBase>()?.SetUIInfo(uiInfo);
        ui.GetComponent<WindowBase>().Show(args);
        ActiveUIs[uiName] = ui; 
        return ui;
    }

    public GameObject GetOrCreateUIInstanceByName(string uiName)
    {
        var uiInfo = uiInfos.Find(ui => ui.uiName == uiName);
        GameObject ui = null;

        // 检查是否已在激活列表中
        if (ActiveUIs.TryGetValue(uiName, out ui))
        {
            return ui;
        }

        // 检查是否在关闭列表中
        if (CloseUIs.TryGetValue(uiName, out ui))
        {
            CloseUIs.Remove(uiName);
            ActiveUIs[uiName] = ui;
            return ui;
        }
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
        return ui;
    }

    public void CloseUI(string uiName, bool isDestroy = false)
    {
        Debug.Log($"[{ModuleName}] CloseUI {uiName}");
        if (ActiveUIs.TryGetValue(uiName, out GameObject ui))
        {
            ActiveUIs.Remove(uiName);
            ClosingUIs[uiName] = ui;
            ui.GetComponent<WindowBase>().Close(isDestroy);
        }
        else
        {
            Debug.Log($"[{ModuleName}] CloseUI {uiName} not found");
        }
    }

    public void FromClosingToCloseUI(string uiName)
    {
        if (ClosingUIs.TryGetValue(uiName, out GameObject ui))
        {
            ClosingUIs.Remove(uiName);
            CloseUIs[uiName] = ui;
        }
    }

    public void RemoveClosingUI(string uiName)
    {
        ClosingUIs.Remove(uiName);
    }

    public void AddCloseUI(string uiName, GameObject ui)
    {
        Debug.Log($"[{ModuleName}] AddCloseUI {uiName}");
        CloseUIs[uiName] = ui;
    }

    public override void Destroy()
    {
        Debug.Log($"[{ModuleName}] UI system test destroyed");
    }
}
