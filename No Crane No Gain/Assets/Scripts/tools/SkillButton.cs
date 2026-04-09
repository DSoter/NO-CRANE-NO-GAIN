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

    public enum e_ButtonStates {

        start,
        released,  
        hovering,
        pressed,

    } 

    [Header("EVENTS")]
    [Header("OnRelease")]
    [SerializeField] UnityEvent<int, int> onReleaseEnter; 
    [SerializeField] UnityEvent<GameObject> onHoverEnter; 

    [SerializeField] Sprite defaultSprite;
    [SerializeField] Sprite[] sprites; // Differents types of sprites for diferent states

    [HideInInspector]
    public e_ButtonStates state;

    private SpriteRenderer currentSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentSprite = GetComponent<SpriteRenderer>();  
        GetComponent<Collider2D>().enabled = true;
        state = e_ButtonStates.start; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseOver()
    {
        onHoverEnter?.Invoke(transform.gameObject);
        // on click 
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
                onReleaseEnter?.Invoke(ID, cost);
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
        currentSprite.sprite = sprites[0];

        // if the button was pressed in the previous frame 
        // then now the button resets
        if(state == e_ButtonStates.pressed)
        {
            state = e_ButtonStates.start;
        }
    }
}
