using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{

    [SerializeField] private AudioSource clawMachineMusic;
    [SerializeField] private AudioSource pythonessMusic;
    [SerializeField] private AudioSource mainMenuMusic;

    private AudioSource currentlyPlaying;

    [SerializeField] private AudioMixer mixer;

    private const string MASTER_VOLUME_PARAM = "MasterVolume";
    private const string MUSIC_VOLUME_PARAM = "MusicVolume";
    private const string SFX_VOLUME_PARAM = "SFXVolume";


    public enum e_Music { 
    
        NONE,
        MAIN_MENU,
        SELECTION,
        CLAW_MACHINE,
        PYTHONESS
        
    }

    private void Start()
    {
        currentlyPlaying = mainMenuMusic;
        mainMenuMusic.Play();

    }

    public void changeMusic(e_Music newMusic) {

        if (currentlyPlaying != null) {
            currentlyPlaying.Stop();
        }

        switch (newMusic) { 
        
            case e_Music.NONE:

                currentlyPlaying = null;

            break;

            case e_Music.MAIN_MENU:

                currentlyPlaying = mainMenuMusic;
                mainMenuMusic.Play();

            break;

            case e_Music.SELECTION:

                //Descomentar En SceneManager -> changeMusic
                Debug.Log("Continue Playing");

            break;

            case e_Music.CLAW_MACHINE:

                currentlyPlaying = clawMachineMusic;
                clawMachineMusic.Play();

            break;

            case e_Music.PYTHONESS:

                currentlyPlaying = pythonessMusic;
                pythonessMusic.Play();

            break;


        };

    }
    public float GetMasterVolume()
    {
        mixer.GetFloat(MASTER_VOLUME_PARAM, out float vol);
        return logToLin(vol);
    }
    public void SetMasterVolume(float volume)
    {
        mixer.SetFloat(MASTER_VOLUME_PARAM, linToLog(volume));
    }
    public float GetMusicVolume()
    {
        mixer.GetFloat(MUSIC_VOLUME_PARAM, out float vol);
        return logToLin(vol);
    }
    public void SetMusicVolume(float volume)
    {
        mixer.SetFloat(MUSIC_VOLUME_PARAM, linToLog(volume));
    }
    public float GetSFXVolume()
    {
        mixer.GetFloat(SFX_VOLUME_PARAM, out float vol);
        return logToLin(vol);
    }
    public void SetSFXVolume(float volume)
    {
        mixer.SetFloat(SFX_VOLUME_PARAM, linToLog(volume));
    }

    float linToLog(float linear)
    {
        return Mathf.Log10(linear) * 20f;
    }
    float logToLin(float logarithmic)
    {
        return Mathf.Pow(10f, logarithmic / 20f);
    }


}
