using UnityEngine;
using UnityEngine.Events;

public class SkillButton : MonoBehaviour
{

    public string m_name;
    public string description;

    public float[] position;

    public int ID;
    public int[] adyacentSkillIDs;
    public int maxLevel;
    public int currentLevel;
    public int cost;

    public bool isUnlocked;
    public bool isUnlockable;
    public bool isVisible;

    public MultiSprite[] skillLevels;

    public enum e_ButtonStates {

        start,
        released,  
        hovering,
        pressed,

    } 

    // SPRITES
    // sprite[0] --> Desbloqueable           (blanco)
    // sprite[1] --> Desbloqueable <Pulsado> (blanco)
    // sprite[2] --> Bloqueado               (gris)
    // sprite[3] --> Bloqueado     <pulsado> (gris)
    // sprite[4] --> Desbloqueado            (amarillo)
    // sprite[5] --> Desbloqueado  <pulsado> (amarillo)
 
    [SerializeField] public Sprite defaultSprite;
    [SerializeField] public Sprite[] sprites; // Differents types of sprites for diferent states


    [Space(20)]
    [Header("EVENTS")]
    [Header("OnRelease")]
    [SerializeField] public UnityEvent<int> onReleaseEnter; 
    [SerializeField] UnityEvent<GameObject> onHoverEnter; 

    /////////////////////////////////////////

    [HideInInspector] public e_ButtonStates state;

    [HideInInspector] public SpriteRenderer currentSprite;
    [HideInInspector] public int idleSprite = 2;
    [HideInInspector] public int pressedSprite = 3; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentSprite = GetComponent<SpriteRenderer>();  
        GetComponent<Collider2D>().enabled = true;
        state = e_ButtonStates.start; 

        // Configurar los sprites iniciales
        //idleSprite    = 2; 
        //pressedSprite = 3;

        currentSprite.sprite = sprites[idleSprite];
    }

    void OnMouseOver()
    {
        onHoverEnter?.Invoke(transform.gameObject);
        // on click 
        if(Input.GetButton("Fire1"))
        {
            // change state to pressed
            currentSprite.sprite = sprites[pressedSprite];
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
                onReleaseEnter?.Invoke(ID);
            }
            // otherwise the cursor is just hovering the button 
            else
            {
                state = e_ButtonStates.hovering;
            }

            // cambia el sprite al botón por defecto (idle)
            // si tuviesemos sprites para el stado hover, 
            // habría que cambiarlo a ese estado 
            currentSprite.sprite = sprites[idleSprite]; 
        }
    }   

    void OnMouseExit()
    {
        currentSprite.sprite = sprites[idleSprite];

        // if the button was pressed in the previous frame 
        // then now the button resets
        if(state == e_ButtonStates.pressed)
        {
            state = e_ButtonStates.start;
        }
    }
}
