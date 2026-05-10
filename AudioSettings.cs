using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [Header("Mixer")]
    public AudioMixer audioMixer;

    [Header("Sliders UI")]
    public Slider musicSlider;
    public Slider sfxSlider;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";

    void Start()
    {
        float musicVol = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float sfxVol = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        SetMusicVolume(musicVol);
        SetSfxVolume(sfxVol);

        musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
    }

    public void OnMusicSliderChanged(float value)
    {
        SetMusicVolume(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();
    }

    public void OnSfxSliderChanged(float value)
    {
        SetSfxVolume(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        PlayerPrefs.Save();
    }

    private void SetMusicVolume(float volume01)
    {
        volume01 = Mathf.Clamp(volume01, 0.0001f, 1f);
        float dB = Mathf.Log10(volume01) * 20f;
        audioMixer.SetFloat("MusicVolume", dB);
    }

    private void SetSfxVolume(float volume01)
    {
        volume01 = Mathf.Clamp(volume01, 0.0001f, 1f);
        float dB = Mathf.Log10(volume01) * 20f;
        audioMixer.SetFloat("SfxVolume", dB);
    }

    void OnDestroy()
    {
        musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSfxSliderChanged);
    }
}