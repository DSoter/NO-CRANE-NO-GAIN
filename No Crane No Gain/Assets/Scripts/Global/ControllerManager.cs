using UnityEngine;
using UnityEngine.Events;
using static ClawController;
using System.Collections;
using static System.TimeZoneInfo;

// Controla todo lo que tiene que ver con el movimiento del gancho

public class ControllerManager : MonoBehaviour 
{
    
    // Consiste en 4 estados
    // 
    // 1 - El jugador no está jugando (no ha metido moneda): 
    //          - No podrá mover el gancho
    //          - La rendija de la moneda parpadeará 
    //
    // 2 - El jugador ha insertado la moneda, pero todavía no ha
    //     pulsado el botón: 
    //          - El gancho ahora se puede mover de lado a lado
    //          - La rendija deja de parpadear
    //
    // 3 - El jugador ha pulsado el espacio (o boton central del ratón):
    //          - El gancho empieza a bajar, y el jugador podrá moverse 
    //            de lado a lado.
    //          - Además, el gancho se abre mientras baja
    //
    // 4 - El jugador vuelve a pulsar el espacio (o lo que sea):
    //          - El gancho se cierra
    //
    //          - El gancho empieza a subir de nuevo

    private enum States {

        NOT_PLAYING,
        PLAYING,
        CRANE_DOWN,
        CRANE_UP,
        FINISHED
    }

    [Header("MACHINE CONTROLS")]

    [SerializeField] private PlayButton playButtonScript;
    [SerializeField] private CoinTrigger coinTriggerScript;
    [SerializeField] private MultiSprite controllerStickScript;
    [SerializeField] private SpriteRenderer controllerStickSprite;
    [SerializeField] private SpriteRenderer coinHighlight;
    [SerializeField] private GameObject[] LightSprites;
    [SerializeField] private FanController fanController;

    [Space(10)]
    [Header("CLAW PHYSICS AND MOVEMENT")]
    [SerializeField] private RopeController rope;
    [SerializeField] private TrolleyMovement trolleyScript;
    [SerializeField] private GameObject clawBase;
    [SerializeField] private HingeJoint2D leftHinge;
    [SerializeField] private HingeJoint2D rightHinge;

    [Space(10)]
    [Header("TIMINGS")]
    [SerializeField] private int highlightsFreq;
    [SerializeField] private float transitionTime;
    [SerializeField] private float timeBeforeClosing;

    [Space(10)]
    [Header("EVENTS")]
    [SerializeField] UnityEvent startLoopMachine;
    [SerializeField] UnityEvent endLoopMachine;

    [Space(10)]
    [Header("REFERENCES")]
    [SerializeField] private GameObject shopObject;

    private States currState;
    private bool   highlightState; // el estado del highlight de la ranura de la moneda (encendido/apagado)
    private int    currTime;
    private float  trolleyVelocity;

    private JointMotor2D lm, rm;
    private bool isClosed = false;
    private bool isLocked = false;
    private bool isInLoop = false;

    private IEnumerator LightsCorroutine;

    private Transform clawInitialTransform;
    private float initialRightHingeMotorSpeed;
    private float initialLeftHingeMotorSpeed;
    

    public float MaxForce
    {
        get
        {
            return leftHinge.motor.maxMotorTorque;
        }
        set
        {
            lm = leftHinge.motor;
            lm.maxMotorTorque = value;
            leftHinge.motor = lm;

            rm = rightHinge.motor;
            rm.maxMotorTorque = value;
            rightHinge.motor = rm;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guardamos posición y fuerzas iniciales de la garra para reiniciarla en un futuro
        clawInitialTransform = clawBase.transform;
        initialLeftHingeMotorSpeed = leftHinge.motor.motorSpeed;
        initialRightHingeMotorSpeed = rightHinge.motor.motorSpeed;
        Debug.Log("INITIAL HINGE SPEEDS: " + initialLeftHingeMotorSpeed + ", " + initialRightHingeMotorSpeed);

        // Inicialización de estados
        currState = States.NOT_PLAYING;
        highlightState = false;
        currTime  = 0;

        
        trolleyVelocity = trolleyScript.velocity;
        lockCrane();
        //LightsCorroutine = _AnimateLight();

    }


    // Update is called once per frame
    void Update()
    {
        if(!isInLoop) {return;}

        configureHighlight();

        if (currState != States.NOT_PLAYING)
        {
            updateStick();
        }


        switch (currState)
        {
            case States.NOT_PLAYING:
                if(coinTriggerScript.state != CoinTrigger.e_TriggerStates.FREE)
                {
                    unlockCrane();
                    coinTriggerScript.state = CoinTrigger.e_TriggerStates.LOCKED;
                    currState = States.PLAYING;
                }
                break;

            case States.PLAYING:
                if (isActionPressed())
                {
                    if (isClosed && !isLocked)
                    {
                        StartCoroutine(OpenClaw());
                    }
                    else if (!isLocked)
                    {
                        rope.ropeDown();
                        currState = States.CRANE_DOWN;
                    }
                }
                break;

            case States.CRANE_DOWN:
                
                if ((isActionPressed() || rope.isWaiting()) && !isLocked)
                {
                    StartCoroutine(CloseClaw());
                }
                break;

            case States.CRANE_UP:
                if (rope.isWaiting() && isActionPressed())
                {
                    
                    currState = States.FINISHED;
                }
                break;

            case States.FINISHED:
                if (!isLocked)
                {
                    StartCoroutine(OpenClaw());
                    lockCrane();
                    coinTriggerScript.state = CoinTrigger.e_TriggerStates.FREE;
                    currState = States.NOT_PLAYING;
                }
                break;

        }

    }


    private bool isActionPressed()
    {
        return playButtonScript.state == PlayButton.e_ButtonStates.released;
    }

    void configureHighlight()
    {
        // If not playing, enable sprite each x seconds
        if (currState == States.NOT_PLAYING)
        {
            if (currTime % highlightsFreq == 0)
            {
                // Enciende/Apaga el highlight
                if (highlightState == false)
                {
                    coinHighlight.enabled = true;
                    highlightState = true;
                }
                else
                {
                    coinHighlight.enabled = false;
                    highlightState = false;

                }
                currTime = 0;
            }
            currTime++;
        }
        else
        {
            // Apaga el highlights
            coinHighlight.enabled = false;
        }
    }
    
    private IEnumerator _AnimateLight()
    {
        while(true)
        {
            LightSprites[0].SetActive(true);
            LightSprites[1].SetActive(false);

            yield return new WaitForSeconds(highlightsFreq/60.0f);


            LightSprites[0].SetActive(false);
            LightSprites[1].SetActive(true);

            yield return new WaitForSeconds(highlightsFreq/60.0f);
        }
    }


    void updateStick()
    {
        
        if (Input.GetKey("a")) 
        {
            controllerStickSprite.sprite = controllerStickScript.Sprites[1];
        }
        else if (Input.GetKey("d"))
        {
            controllerStickSprite.sprite = controllerStickScript.Sprites[2];
        }
        else 
        {
            controllerStickSprite.sprite = controllerStickScript.Sprites[0];
        }
    }

    /***
    *
    *  lockCrane() se llama cuando el estado de la máquina es
    *  == a NOT_READY. En este punto el gancho no debería moverse
    *  por lo que se modifica la velocidad de la base a 0, y se 
    *  modifica la variable de estado isReady, que se encuentra
    *  en uno de los scripts del gancho, para que no actualice
    *  ninguno de sus estados. 
    *   
    */

    void lockCrane()
    {
        // set the trolley Velocity to 0 to lock the movement of the claw
        trolleyVelocity = trolleyScript.velocity;
        trolleyScript.velocity = 0;
        
    }

    void unlockCrane()
    {
        // set the trolley Velocity to the startup velocity 
        trolleyVelocity = trolleyScript.velocitySecondary;
        trolleyScript.velocity = trolleyVelocity;
        
    }
    

    IEnumerator OpenClaw()
    {
        isLocked = true;

        lm = leftHinge.motor;
        lm.motorSpeed *= -1;
        leftHinge.motor = lm;

        rm = rightHinge.motor;
        rm.motorSpeed *= -1;
        rightHinge.motor = rm;

        yield return new WaitForSeconds(transitionTime);

        isClosed = false;
        isLocked = false;
    }

    IEnumerator CloseClaw()
    {
        isLocked = true;
        rope.stopRope();

        yield return new WaitForSeconds(timeBeforeClosing);

        lm = leftHinge.motor;
        lm.motorSpeed *= -1;
        leftHinge.motor = lm;

        rm = rightHinge.motor;
        rm.motorSpeed *= -1;
        rightHinge.motor = rm;

        yield return new WaitForSeconds(transitionTime);

        rope.ropeUp();
        currState = States.CRANE_UP;

        isClosed = true;
        isLocked = false;
    }



    // EVENT METHODS

    public void startLoop()
    {

        LightsCorroutine = _AnimateLight();

        StartCoroutine(LightsCorroutine);

        isInLoop = true;

        if(isClosed)
        {
            StartCoroutine(OpenClaw());
        }

        lockCrane();
        currState = States.NOT_PLAYING; 
        coinTriggerScript.state = CoinTrigger.e_TriggerStates.FREE;

        startLoopMachine?.Invoke();
        if(fanController != null)
            fanController.StartFanCycle();
    }
    
    public void endLoop()
    {
        rope.ropeUp();

        StopCoroutine(LightsCorroutine);
        isInLoop = false;

        currState = States.NOT_PLAYING; 
        coinTriggerScript.state = CoinTrigger.e_TriggerStates.FREE;

        if(fanController != null)
            fanController.StopFanCycle();

        resetCraneMachine();

        endLoopMachine?.Invoke();
    }

    private void resetCraneMachine() 
    {
        clawBase.transform.position = clawInitialTransform.position;
        clawBase.transform.rotation = clawInitialTransform.rotation;
        resetClaw();
        rope.ResetRope();
    }

    private void resetClaw()
    {
        lm = leftHinge.motor;
        lm.motorSpeed = initialLeftHingeMotorSpeed;
        leftHinge.motor = lm;

        rm = rightHinge.motor;
        rm.motorSpeed = initialRightHingeMotorSpeed;
        rightHinge.motor = rm;

        isClosed = false;
        isLocked = false;
    }

}


