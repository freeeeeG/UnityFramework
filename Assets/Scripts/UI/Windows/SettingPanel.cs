using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : WindowBase
{
    public Slider musicVolumeSlider;
    public Slider soundVolumeSlider;
    public TMP_Dropdown languageDropdown;
    public Toggle isFullscreenToggle;

    public Button returnButton;

    public override void OnAwake()
    {
        base.OnAwake();
        BindView();
        returnButton.onClick.AddListener(OnClickReturnButton);
        musicVolumeSlider.onValueChanged.AddListener(
            (value) => SettingModel.Instance.musicVolume.SetValue(value)
        );
        soundVolumeSlider.onValueChanged.AddListener(
            (value) => SettingModel.Instance.soundVolume.SetValue(value)
        );
        languageDropdown.onValueChanged.AddListener(
            (value) => SettingModel.Instance.language.SetValue((Language)value)
        );
        isFullscreenToggle.onValueChanged.AddListener(
            (value) => SettingModel.Instance.isFullscreen.SetValue(value)
        );
    }

    public override void OnShow(params object[] args)
    {
        base.OnShow(args);
    }

    public override void OnClose()
    {
        base.OnClose();
        SettingModel.Instance.SaveData();
    }

    void BindView()
    {
        SettingModel.Instance.musicVolume.AddChangeListener(
            (oldValue, newValue) =>
            {
                musicVolumeSlider.value = newValue;
            }
        );
        SettingModel.Instance.soundVolume.AddChangeListener(
            (oldValue, newValue) =>
            {
                soundVolumeSlider.value = newValue;
            }
        );
        SettingModel.Instance.language.AddChangeListener(
            (oldValue, newValue) =>
            {
                languageDropdown.value = (int)newValue;
                languageDropdown.captionText.text = newValue.ToString();
            }
        );
        SettingModel.Instance.isFullscreen.AddChangeListener(
            (oldValue, newValue) =>
            {
                isFullscreenToggle.isOn = newValue;
            }
        );
    }

    void OnClickReturnButton()
    {
        Debug.Log("OnClickReturnButton");
        CloseMySelf();
    }
}
