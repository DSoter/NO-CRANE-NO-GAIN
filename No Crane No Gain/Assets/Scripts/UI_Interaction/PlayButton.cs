using UnityEngine;

public class PlayButton : MonoBehaviour
{
    public enum e_ButtonStates {

        start,
        released,  
        hovering,
        pressed,

    } 

    [SerializeField] Sprite defaultSprite;
    [SerializeField] Sprite[] sprites; // Differents types of sprites for diferent states
    
    [HideInInspector]
    public e_ButtonStates state;

    private bool isTriggering;
    private SpriteRenderer currentSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentSprite = GetComponent<SpriteRenderer>();
        state = e_ButtonStates.start;
        isTriggering = false;
    }


    // Update is called once per frame
    void Update()
    {
        updateSprite();

    }


    /***
    * 
    *  Update Sprite Se encarda de Actualizar los sprites y estados de
    *  el botón cuando se interactua con el Y EL CURSOR NO SE ENCUENTRA
    *  SOBRE EL.
    *
    */
    void updateSprite()
    {
        // if the cursor is on top of the button ignore inputs
        if (isTriggering) {return;}

        // on click and hold
        if (Input.GetMouseButton(2) || Input.GetKey("space"))
        {
            // change state to pressed
            currentSprite.sprite = sprites[1];
            state = e_ButtonStates.pressed;
        }
        else
        {
            // if the button was pressed in the previous frame
            // then in the current frame it has been released
            if(state == e_ButtonStates.pressed)
            {
                state = e_ButtonStates.released;
            }
            else
            {
                state = e_ButtonStates.start;
            }

            currentSprite.sprite = sprites[0];
        }
    }


    void OnMouseOver()
    {
        isTriggering = true;
        // on click and hold
        if(Input.GetButton("Fire1"))
        {
            // change state to pressed
            currentSprite.sprite = sprites[1];
            state = e_ButtonStates.pressed;
        }
        // if only hovering
        else
        {   
            // if the button was pressed in the previous frame
            // then in the current frame it has been released
            if(state == e_ButtonStates.pressed)
            {
                state = e_ButtonStates.released;
            }
            // otherwise the cursor is just hovering the button 
            else
            {
                state = e_ButtonStates.hovering;
            }
            currentSprite.sprite = sprites[0];
        }
    }   

    void OnMouseExit()
    {
        isTriggering = false;
        currentSprite.sprite = sprites[0];

        // if the button was pressed in the previous frame 
        // then now the button resets
        if(state == e_ButtonStates.pressed)
        {
            state = e_ButtonStates.start;
        }
    }
}

