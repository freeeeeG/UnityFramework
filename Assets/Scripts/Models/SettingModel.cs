using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public enum Language
{
    Chinese,
    English,
}

public class SettingModel : ModelBase<SettingModel>
{
    public ObservableFloat musicVolume = new ObservableFloat(50);
    public ObservableFloat soundVolume = new ObservableFloat(50);
    public ObservableField<Language> language = new ObservableField<Language>(Language.Chinese);
    public ObservableBool isFullscreen = new ObservableBool(true);
}
