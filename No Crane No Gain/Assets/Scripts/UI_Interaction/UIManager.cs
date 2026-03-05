using UnityEngine;

public class UIManager : MonoBehaviour
{

    Vector3 mousePos;
    [SerializeField] GameObject[] sceneButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    

        
    }

    // Update is called once per frame
    void Update()
    {   
        mousePos = Input.mousePosition;
        foreach(GameObject obj in sceneButtons)
        {
        

        }

    }
}
