using UnityEngine;

public class PlayWinSound : MonoBehaviour
{

    AudioSource winAudio;

    private void OnEnable()
    {
        winAudio = GetComponent<AudioSource>();
        winAudio.PlayOneShot(winAudio.clip);
    }

}
