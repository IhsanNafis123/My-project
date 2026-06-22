using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettings : MonoBehaviour
{
    [Header("Music")]
    public Slider musicSlider;
    public TMP_Text musicPercent;
    public AudioSource bgm;

    [Header("SFX")]
    public Slider sfxSlider;
    public TMP_Text sfxPercent;

    public AudioSource buttonClick;
    public AudioSource hornSound;
    public AudioSource engineSound;
    public AudioSource brakeSound;
    public AudioSource winSound;

    void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 75);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 75);

        UpdateMusic(musicSlider.value);
        UpdateSFX(sfxSlider.value);

        musicSlider.onValueChanged.AddListener(UpdateMusic);
        sfxSlider.onValueChanged.AddListener(UpdateSFX);
    }

    public void UpdateMusic(float value)
    {
        bgm.volume = value / 100f;

        musicPercent.text = Mathf.RoundToInt(value) + "%";

        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void UpdateSFX(float value)
    {
        float volume = value / 100f;

        buttonClick.volume = volume;
        hornSound.volume = volume;
        engineSound.volume = volume;
        brakeSound.volume = volume;
        winSound.volume = volume;

        sfxPercent.text = Mathf.RoundToInt(value) + "%";

        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}