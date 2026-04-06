using UnityEngine;
using static ClawController;
using System.Collections;
using static System.TimeZoneInfo;

// Controla todo lo que tiene que ver con el movimiento del gancho

public class ControllerManager : Singleton<ControllerManager>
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

    [Space(10)]
    [Header("CLAW PHYSICS AND MOVEMENT")]
    [SerializeField] private RopeController rope;
    [SerializeField] private TrolleyMovement trolleyScript;
    [SerializeField] private HingeJoint2D leftHinge;
    [SerializeField] private HingeJoint2D rightHinge;

    [Space(10)]
    [Header("TIMINGS")]
    [SerializeField] private int highlightsFreq = 60;
    [SerializeField] private float transitionTime = 1.0f;
    [SerializeField] private float timeBeforeClosing = 0.5f;


    private States currState;
    private bool   highlightState; // el estado del highlight de la ranura de la moneda (encendido/apagado)
    private int    currTime;
    private float  trolleyVelocity;

    private JointMotor2D lm, rm;
    private bool isClosed = false;
    private bool isLocked = false;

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

        // Inicialización de estados
        currState = States.NOT_PLAYING;
        highlightState = false;
        currTime  = 0;

        
        trolleyVelocity = trolleyScript.velocity;
        lockCrane();

    }


    // Update is called once per frame
    void Update()
    {

        configureHighlight();
        checkButtonPressDown();


        if (currState != States.NOT_PLAYING)
        {
            updateStick();
        }
        /*
        bool isActionPressed = (playButtonScript.state == PlayButton.e_ButtonStates.released) || 
            Input.GetKeyDown(KeyCode.Space) || 
            Input.GetKeyUp(KeyCode.Mouse2);*/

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
    
        
    /***
    *
    *   checkButtonPressDown() Comprueba si el Botón del gamepad ha sido pulsado
    *   observando el cambio en la bariable del botón "state".
    *   
    *   Si el estado del boton se muestra en "release", eso significa un cambio de fase.
    *   Los diferentes estados están descritos arriba del todo, y este método solo será 
    *   vigente cuando checkCoinTrigger() cambie el estado a STARTED
    */
    void checkButtonPressDown()
    {
        if(playButtonScript.state != PlayButton.e_ButtonStates.released ) {return;}

        switch(currState)
        {
            case States.PLAYING:
                
                    if (isClosed && !isLocked)
                    {
                        StartCoroutine(OpenClaw());
                    }
                    else if (!isLocked)
                    {
                        rope.ropeDown();
                        currState = States.CRANE_DOWN;
                    }
                
                break;

            case States.CRANE_DOWN:
                if (rope.isWaiting() && !isLocked)
                {
                    StartCoroutine(CloseClaw());
                }
                break;

            case States.CRANE_UP:
                if (rope.isWaiting())
                {
                    currState = States.FINISHED;
                }
                break;
        }

        //Debug.Log(currState);

    }
    


    void updateStick()
    {
        // I
        if (Input.GetKey("a") || Input.GetButton("Fire1")) 
        {
            controllerStickSprite.sprite = controllerStickScript.Sprites[1];
        }
        else if (Input.GetKey("d") || Input.GetButton("Fire2"))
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
        //clawScript.isReady = false;
    }

    void unlockCrane()
    {
        // set the trolley Velocity to the startup velocity 
        trolleyVelocity = trolleyScript.velocitySecondary;
        trolleyScript.velocity = trolleyVelocity;
        //clawScript.isReady = true;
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
    

}


