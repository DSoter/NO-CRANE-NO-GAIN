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
        // on input
        if((Input.GetKeyDown(KeyCode.C)) && state != e_TriggerStates.LOCKED)
        {
            if (EconomyManager.Instance.hasCoins(GetComponentsInParent<MachineInfo>()[0].MachineInitialCost_s)) // CAMBIAR 
            {
                state = e_TriggerStates.TRIGGERED;
                EconomyManager.Instance.removeCoins(GetComponentsInParent<MachineInfo>()[0].MachineInitialCost_s); 

            }
            else
            {
                //play Wrong Sound
            }
        }

    }

    void OnMouseOver() 
    {
        // on click
        //if(Input.GetButtonDown("Fire1") && state != e_TriggerStates.LOCKED)
        //{
        //    state = e_TriggerStates.TRIGGERED; 
        //}
    }

}
