using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class MachineSelector : Singleton<MachineSelector>
{
    [SerializeField] GameObject MachineListParent;

    [SerializeField] GameObject[] machinePrefavArray_s;
    
    private MachineInfo[] machineInfoArray;
    
    [SerializeField] int  currentSelectedMachine_s; //[ 0 , N ] 
    int previousMachine = 0;
    
    [SerializeField] bool isInMachineElection_s; 

    [SerializeField] UnityEvent<int> sendSelectedEvent_e;

    [SerializeField] float MachineViewOffset_s;
    [SerializeField] float MachineScrollOffset_s;
    [SerializeField] float ScaleWhenNotSelected_s;
        
        
    [SerializeField] float inputIdleTime_s;
    [SerializeField] float inputTimeout_s;

    [SerializeField] float lerpTime_s;

    [SerializeField] Color destColor_s;
    [SerializeField] Color origColor_s;

    private int maxMachineCount;   

    IEnumerator GoToRoutine;

    void Start()
    {   
        maxMachineCount = machinePrefavArray_s.Length;

        List<MachineInfo> tempList = new List<MachineInfo>();

        Vector3 _offset = new Vector3(0.0f,0.0f,0.0f);
        int index = 0;
        foreach(GameObject obj in machinePrefavArray_s)
        {   
            
            GameObject _clone = Instantiate(obj, _offset, Quaternion.identity, MachineListParent.transform);
            
            if( index != 0 ) 
            {
                _clone.transform.localScale = new Vector3(ScaleWhenNotSelected_s, ScaleWhenNotSelected_s,1.0f);
                _clone.GetComponent<SpriteRenderer>().color = origColor_s;

            }
            
            tempList.Add(_clone.GetComponent<MachineInfo>());

            _offset.x += MachineScrollOffset_s;
            index++;
        }
        machineInfoArray = tempList.ToArray();
  
        MachineListParent.transform.position = new Vector3(-MachineViewOffset_s, 0.0f,0.0f);

    }

    void Update()
    {
        if(!isInMachineElection_s) { return; }

        // Right Input
        if(Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) 
        {
            
            StartCoroutine(_StartSwipeLeft());

        }

        // LeftInput
        if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            StartCoroutine(_StartSwipeRight());
        }

        // Enter
        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            send_selected_machine();
        }

        
    }


    private bool isGoingLeft;
    private bool buttonWasReleasedLeft;

    IEnumerator _StartSwipeLeft()
    {   
        buttonWasReleasedLeft = false;
        IEnumerator checkForRelease = _checkButtonReleaseLeft();
        StartCoroutine(checkForRelease);

        
        goLeft();
        if (!buttonWasReleasedLeft)
            yield return new WaitForSeconds(inputIdleTime_s);


        if(!buttonWasReleasedLeft)
        {
            while(!buttonWasReleasedLeft)
            {
                goLeft();

                yield return new WaitForSeconds(inputTimeout_s);
            }
        }

        StopCoroutine(checkForRelease);
    }




    IEnumerator _checkButtonReleaseLeft()
    {
        while(true)
        {
            if(Input.GetKeyUp("a") || Input.GetKeyUp(KeyCode.LeftArrow))
            {
                buttonWasReleasedLeft = true;
                break;
            }
            yield return null;
        }
    }


    private void goLeft()
    {
        if(isInTransit) return;

        if( currentSelectedMachine_s <= 0 )
        {
            currentSelectedMachine_s = 0;
            // TODO -> Play Error Sound or smthng idk
        }
        else
        { 

            previousMachine = currentSelectedMachine_s;
            currentSelectedMachine_s--;

            Debug.Log("Going LEFT");

            GoToRoutine = _goToMachine(previousMachine, currentSelectedMachine_s);
            StartCoroutine(GoToRoutine);


        }
    }


    private bool buttonWasReleasedRight;


    IEnumerator _StartSwipeRight()
    {
        buttonWasReleasedRight = false;
        
        IEnumerator checkForRelease = _checkButtonReleaseRight();
        StartCoroutine(checkForRelease);
        
        goRight();
        
        if(!buttonWasReleasedRight)
            yield return new WaitForSeconds(inputIdleTime_s);


        if(!buttonWasReleasedRight)
        {
            while(!buttonWasReleasedRight)
            {
                goRight();

                yield return new WaitForSeconds(inputTimeout_s);
            }
        }

        StopCoroutine(checkForRelease);
            
    }

    IEnumerator _checkButtonReleaseRight()
    {
        while(!buttonWasReleasedRight)
        {
            if(Input.GetKeyUp("d") || Input.GetKeyUp(KeyCode.RightArrow))
            {
                buttonWasReleasedRight = true;
                break;

            }
            yield return null;
        }
    }


    private void goRight()
    {
        if (isInTransit) 
            return;


        if( currentSelectedMachine_s >= maxMachineCount - 1 )
        {
            currentSelectedMachine_s = maxMachineCount - 1;
            // TODO -> Lo mismo que arriba tolay
        }
        else 
        {
            previousMachine = currentSelectedMachine_s;
            currentSelectedMachine_s++;

            Debug.Log("GOING RIGHT");
            GoToRoutine = _goToMachine(previousMachine,currentSelectedMachine_s);
            StartCoroutine(GoToRoutine);
                

        }
    }



    private bool isInTransit;
    IEnumerator _goToMachine(int fromMachineIndex, int toMachineIndex)
    {   
        isInTransit = true;

        //Debug.Log("Lerping To: INDEX -> "  + toMachineIndex + " \t POSITION -> " + machineInfoArray[toMachineIndex].transform.localPosition.x);

        float origPosition = machineInfoArray[fromMachineIndex].transform.localPosition.x + MachineViewOffset_s;
        float destPosition = machineInfoArray[toMachineIndex].transform.localPosition.x + MachineViewOffset_s;

        float destScale   = ScaleWhenNotSelected_s;
        float originScale = 1.0f;

        SpriteRenderer _renderOrg  = machineInfoArray[fromMachineIndex].gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer _renderDest = machineInfoArray[toMachineIndex].gameObject.GetComponent<SpriteRenderer>();

        Color origColor = _renderOrg.color;
        Color destColor = _renderDest.color;


        Vector3 _newPos = new Vector3(origPosition,0.0f,0.0f);

        while (Mathf.Abs(_newPos.x - destPosition) >= 0.001f)
        {
            _newPos.x += (destPosition - _newPos.x) * lerpTime_s * Time.deltaTime * 100.0f; 
            _newPos.y = MachineListParent.transform.position.y;
            //_newPos.y = 0;

            originScale += (ScaleWhenNotSelected_s - originScale) * lerpTime_s * Time.deltaTime * 100.0f;
            destScale += (1.0f - destScale) * lerpTime_s; 

            origColor += (origColor_s - origColor) * lerpTime_s * Time.deltaTime * 100.0f;
            destColor += (destColor_s - destColor) * lerpTime_s * Time.deltaTime * 100.0f;

            _renderOrg.color = origColor;
            _renderDest.color = destColor;

            machineInfoArray[fromMachineIndex].transform.localScale = new Vector3(originScale, originScale, 1.0f);
            machineInfoArray[toMachineIndex].transform.localScale = new Vector3(destScale, destScale, 1.0f);
      
            MachineListParent.transform.position = -_newPos;

            yield return null;
        }

        isInTransit = false;
    }

    private void Animate_Machines()
    {

    }

    private void swipe_Right()
    {  

    }

    private void swipe_Left()
    {

    }

    public void send_selected_machine()
    {
        int _id = machineInfoArray[currentSelectedMachine_s].MachineID_s;

        if(EconomyManager.Instance.hasCoins(machineInfoArray[currentSelectedMachine_s].MachineInitialCost_s))
        {
            Debug.Log($"Manda la selectedMachine en MachineSelector {currentSelectedMachine_s}");
            sendSelectedEvent_e?.Invoke(_id);
        }
        else
        {
            Debug.Log("No tienes suficientes monedas para seleccionar esta máquina.");
            // Reproducir sonido de error
            return;
        }
    }


    public void enter_Scene()
    {

        //currentSelectedMachine_s = 0;
        isInMachineElection_s = true;
    }

    public void exit_Scene()
    {
        isInMachineElection_s = false;
    }
}
