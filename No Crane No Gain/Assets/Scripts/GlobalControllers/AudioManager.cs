using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField] private AudioSource clawMachineMusic;
    [SerializeField] private AudioSource pythonessMusic;
    [SerializeField] private AudioSource mainMenuMusic;

    private AudioSource currentlyPlaying;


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

}
