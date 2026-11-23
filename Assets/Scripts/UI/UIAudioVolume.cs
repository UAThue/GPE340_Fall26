using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class UIAudioVolume : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider mainVolumeSlider;
    public Slider sFXVolumeSlider;
    public Slider musicVolumeSlider;

    public TMP_Dropdown resolutionDropdown;
    public Toggle isFullScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetAudioSliders();
        SetFullscreenToggle();
        SetResoultionDropdown();
    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void SetResoultionDropdown()
    {
        List<string> resolutionList = new List<string>();
        for (int i = 0; i < Screen.resolutions.Length; i++)
        {
            resolutionList.Add(Screen.resolutions[i].width + "x" + Screen.resolutions[i].height + " :" + Screen.resolutions[i].refreshRateRatio);
        }
        // Clear the dropdown
        resolutionDropdown.ClearOptions();

        // Add those options to the dropdown
        resolutionDropdown.AddOptions(resolutionList);
    }

    public void SetScreenResolution()
    {
        Screen.SetResolution(Screen.resolutions[resolutionDropdown.value].width, Screen.resolutions[resolutionDropdown.value].height, isFullScreen.isOn);
    }


    public void SetFullscreenToggle()
    {
        isFullScreen.isOn = Screen.fullScreen;
    }

    public void SetFullscreen()
    {
        Screen.fullScreen = isFullScreen.isOn;
    }

    public void SetAudioSliders()
    {
        float tempFloat = 0;
        audioMixer.GetFloat("MasterVolume", out tempFloat);
        mainVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));

        audioMixer.GetFloat("MusicVolume", out tempFloat);
        musicVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));

        audioMixer.GetFloat("SFXVolume", out tempFloat);
        sFXVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, tempFloat / 20.0f));
    }

    public void OnMainVolumeSliderChange ()
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(mainVolumeSlider.value) * 20);
    }

    public void OnSFXVolumeSliderChange()
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(sFXVolumeSlider.value) * 20);
    }

    public void OnMusicVolumeSliderChange()
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(musicVolumeSlider.value) * 20);
    }
}
