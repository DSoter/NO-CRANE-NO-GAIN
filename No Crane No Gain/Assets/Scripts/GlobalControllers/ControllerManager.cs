using UnityEngine;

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

    [SerializeField] GameObject controller;
    [SerializeField]        int highlightsFreq; 
    
    // Referencia a objetos del Gamepad (controller)
    private GameObject     crane;
    private GameObject     playButton;
    private GameObject     coinTrigger;
    private GameObject     controllerStick;
    private PlayButton     playButtonScript;
    private CoinTrigger    coinTriggerScript;
    private MultiSprite    controllerStickScript;
    private SpriteRenderer controllerStickSprite;
    private SpriteRenderer coinHighlight;

    private States currState;
    private bool   highlightState; // el estado del highlight de la ranura de la moneda (encendido/apagado)
    private int    currTime;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // Inicialización de estados
        currState = States.NOT_PLAYING;
        highlightState = false;
        currTime  = 0;


        // Obtener los componentes
        playButton        = controller.transform.GetChild(0).gameObject;
        coinHighlight     = controller.transform.GetChild(1).GetComponent<SpriteRenderer>();
        coinTrigger       = controller.transform.GetChild(2).gameObject;
        controllerStick   = controller.transform.GetChild(3).gameObject;
        
        playButtonScript  = playButton.GetComponent<PlayButton>();
        coinTriggerScript = coinTrigger.GetComponent<CoinTrigger>();
        controllerStickScript = controllerStick.GetComponent<MultiSprite>();
        controllerStickSprite = controllerStick.GetComponent<SpriteRenderer>();

    }


    // Update is called once per frame
    void Update()
    {

        configureHighlight();
        checkCoinTrigger();
        checkButtonPressDown();  
    
        if(currState != States.NOT_PLAYING)
        {
            updateStick();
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
            case States.PLAYING: {
                currState = States.CRANE_DOWN;
                break;
            }
            case States.CRANE_DOWN: {
                currState = States.CRANE_UP;
                break;
            }
            case States.CRANE_UP: {
                currState = States.FINISHED;
                break;
            }
        }

        //Debug.Log(currState);

    }


    /***
    *   
    *   checkCoinTrigger() Funciona de una manera muy similar a checkButtonPressDown(),
    *   observando el cambio en la bariable del trigger ubicado en la ranura donde se 
    *   inserta la moneda.
    *   Cuando la moneda es insertada, y el ControllerManager lee la variable en estado
    *   TRIGGERED, la cambia a LOCKED, de forma que el trigger queda dehabilitado.
    *   
    *   Hasta que no termine la secuencia de la máquina y no haga falta volver a insertar 
    *   una moneda, el ControllerManager no cambiará la variable de estado a FREE. 
    *
    */ 
    void checkCoinTrigger()
    {   
        if(coinTriggerScript.state == CoinTrigger.e_TriggerStates.FREE) {return;}

        switch (currState)
        {
            case States.NOT_PLAYING: {
                coinTriggerScript.state = CoinTrigger.e_TriggerStates.LOCKED;
                currState = States.PLAYING;
                break;
            }
            case States.FINISHED: {
                coinTriggerScript.state = CoinTrigger.e_TriggerStates.FREE;
                currState = States.NOT_PLAYING;
                break;
            }
        }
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

}


