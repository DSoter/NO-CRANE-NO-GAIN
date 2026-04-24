using UnityEngine;

public class AudioManager : MonoBehaviour
{

    private AudioSource currentlyPlaying = null;

    [SerializeField] private AudioSource clawMachineMusic;
    [SerializeField] private AudioSource pythonessMusic;
    [SerializeField] private AudioSource mainMenuMusic;

    public enum e_Music { 
    
        NONE,
        MAIN_MENU,
        CLAW_MACHINE,
        PYTHONESS
        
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
