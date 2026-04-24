using System;
using UnityEngine;
using UnityEngine.Events;

public class Basket : MonoBehaviour
{

    [Header("LINKS")]

    [SerializeField] UnityEvent<GameObject> onItemTrigger;
    [SerializeField] AudioSource coinSound;

    [Space(5)]

    [Header("Pitch Variation")]

    [SerializeField] private float basePitch = 1;
    [SerializeField] private float pitchVariation = 0.3f; 

    private System.Random random = new System.Random();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 7) {

            foreach(Collider2D col in collision.gameObject.GetComponents<Collider2D>()) {
                col.enabled = false;
            }

            onItemTrigger?.Invoke(collision.gameObject);

            playCoinSound();

        }

    }

    private void playCoinSound()
    {
        float newPitch = basePitch + random.Next(-1, 1) * pitchVariation;
        coinSound.pitch = newPitch;
        coinSound.PlayOneShot(coinSound.clip);
    }


}
