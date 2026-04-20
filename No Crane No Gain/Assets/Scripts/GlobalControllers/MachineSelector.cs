using UnityEngine;
using UnityEngine.Events;

public class MachineSelector : MonoBehaviour
{

    [SerializeField] GameObject[] machinePrefavArray_s;
    [SerializeField] Sprite[] machineSprites_s; // [ 0 , N -1 ]      N -> número de máquina  
    [SerializeField] SpriteRenderer renderer_s;

    [SerializeField] int  currentSelectedMachine_s; //[ 1 , N ]    
    [SerializeField] bool isInMachineElection_s; 

    [SerializeField] UnityEvent<int> sendSelectedEvent_e;


    private int maxMachineCount;   

    void Start()
    {   
        maxMachineCount = machineSprites_s.Length;
    }

    void Update()
    {
        if(!isInMachineElection_s) { return; }


        // Right Input
        if(Input.GetKey("a") || Input.GetKey(KeyCode.LeftArrow)) 
        {
            if( currentSelectedMachine_s <= 1)
                currentSelectedMachine_s = machineSprites_s.Length;
            
            else 
                currentSelectedMachine_s--;
            

            renderer_s.sprite = machineSprites_s[currentSelectedMachine_s - 1];

        }

        // LeftInput
        if(Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow))
        {
            if( currentSelectedMachine_s >= machineSprites_s.Length)
                currentSelectedMachine_s = 1;
            
            else 
                currentSelectedMachine_s++;
                
            renderer_s.sprite = machineSprites_s[currentSelectedMachine_s - 1];

        }

        // Enter
        if(Input.GetKey(KeyCode.Return))
        {
            send_selected_machine();
        }

        
    }


    public void send_selected_machine()
    {
        sendSelectedEvent_e?.Invoke(currentSelectedMachine_s);
    }
}
