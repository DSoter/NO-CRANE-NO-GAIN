using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class OptionsMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private SceneManager sceneManager;
    
    [Space(5)]
    [Header("Sliders")]
    [SerializeField] private Slider masterVolume;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private Slider sfxVolume;
    private void Start()
    {
        masterVolume.value = audioManager.GetMasterVolume();
        musicVolume.value = audioManager.GetMusicVolume();
        sfxVolume.value = audioManager.GetSFXVolume();
    }
    public void OnMasterVolumeChanged()
    {
        audioManager.SetMasterVolume(masterVolume.value);
    }
    public void OnMusicVolumeChanged()
    {
        audioManager.SetMusicVolume(musicVolume.value);
    }
    public void OnSFXVolumeChanged()
    {
        audioManager.SetSFXVolume(sfxVolume.value);
    }

    public void OnGoToMainMenu()
    {
        sceneManager.TogglePauseMenu();
        sceneManager.returnToMenu();

    }

    public void OnContinue() 
    {
        sceneManager.TogglePauseMenu();
    }
}