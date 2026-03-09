using UnityEngine;

public class CoinTrigger : MonoBehaviour
{

    public enum e_TriggerStates {

        FREE,       // FREE -> Se debe introducir la moneda
        TRIGGERED,  // TRIGGERED -> Señal para el ControllerManager para que cambie de estado
        LOCKED      // LOCKED   -> El ControllerManager cambia la variable y 
                    //              bloquea el Trigger hasta que lo libere cuando el gancho termine

    }

    [HideInInspector]
    public e_TriggerStates state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = e_TriggerStates.FREE;
    }   

    // Update is called once per frame
    void Update()
    {
        // on click
        if(Input.GetKeyDown("c") && state != e_TriggerStates.LOCKED)
        {
            state = e_TriggerStates.TRIGGERED; 
        }
    }

    void OnMouseOver()
    {
        // on click
        if(Input.GetButtonDown("Fire1") && state != e_TriggerStates.LOCKED)
        {
            state = e_TriggerStates.TRIGGERED; 
        }
    }

}
