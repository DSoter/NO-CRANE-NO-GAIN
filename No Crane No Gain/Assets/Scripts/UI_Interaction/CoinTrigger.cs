using NUnit.Framework.Internal.Execution;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class CoinTrigger : MonoBehaviour
{

    public enum e_TriggerStates {

        FREE,       // FREE -> Se debe introducir la moneda
        TRIGGERED,  // TRIGGERED -> Señal para el ControllerManager para que cambie de estado
        LOCKED      // LOCKED   -> El ControllerManager cambia la variable y 
                    //              bloquea el Trigger hasta que lo libere cuando el gancho termine

    }

    [SerializeField] private GameObject visualHint;
    [SerializeField] private float timeUntilShowingHint = 3;
    private float showHintTimer = 0;
    private bool isShowingHint = false;

    [HideInInspector]
    public e_TriggerStates state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = e_TriggerStates.FREE;
        visualHint.SetActive(false);
    }   

    // Update is called once per frame
    void Update()
    {

        if (state != e_TriggerStates.LOCKED)
        {
            showHintTimer += Time.deltaTime;

            // on input
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (EconomyManager.Instance.hasCoins(GetComponentInParent<MachineInfo>().MachineInitialCost_s)) // CAMBIAR 
                {
                    state = e_TriggerStates.TRIGGERED;
                    EconomyManager.Instance.removeCoins(GetComponentInParent<MachineInfo>().MachineInitialCost_s);

                    visualHint.SetActive(false);
                    isShowingHint = false;
                    showHintTimer = 0;
                }
                else
                {
                    //play Wrong Sound
                }
            }
        }

        if(showHintTimer >= timeUntilShowingHint && !isShowingHint){
            visualHint.SetActive(true);
            isShowingHint = true;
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
