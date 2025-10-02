using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using UnityEditor.Build;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "UIInfo", menuName = "UIInfo", order = 1)]
public class UIInfo : ScriptableObject
{
    public string uiName;
    public GameObject uiPrefab;
    public UIType uiType;
    public UILayer uiLayer;
}

public enum UIType
{
    Normal,
    Popup,
    Dialog,
    Toast,
    Default,
    StartUI,
}

public enum UILayer
{
    Background,
    Middle,
    Foreground,
}
