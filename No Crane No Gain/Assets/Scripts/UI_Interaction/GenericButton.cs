using UnityEngine;

public class GenericButton : MonoBehaviour
{

    //[System.Serializable]
    public enum e_ButtonStates {

        released,  
        hovering,
        pressed,

    } 

    [SerializeField] Sprite defaultSprite;
    [SerializeField] Sprite[] sprites; // Differents types of sprites for diferent states

    public e_ButtonStates state;

    private SpriteRenderer currentSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentSprite = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseOver()
    {

        if(Input.GetButton("Fire1") && sprites[1] != null)
        {
            currentSprite.sprite = sprites[1];
        }
        else
        {
            currentSprite.sprite = sprites[0];
        }
    }   

    void OnMouseExit()
    {
        currentSprite.sprite = sprites[0];
    }
}
