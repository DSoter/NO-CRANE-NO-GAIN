using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ClawController : MonoBehaviour
{
    [Header("Object Dependencies")]
    [SerializeField] private HingeJoint2D leftHinge, rightHinge;
    private RopeController rope;

    [Header("Timings")]
    [SerializeField] private float transitionTime = 1;
    [SerializeField] private float timeBeforeClosing = 0.5f;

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


    public enum ClawState {
        Ready, MovingDown, MovingUp
    }
    private ClawState state = ClawState.Ready;

    private void Start()
    {
        rope = GetComponent<RopeController>();

    }

    private void Update()
    {

        switch (state) { 
        
            case ClawState.Ready:
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse2)) {
                    if (isClosed && !isLocked)
                    {
                        StartCoroutine(OpenClaw());
                    }
                    else {
                        rope.ropeDown();
                        state = ClawState.MovingDown;
                    }
                }
                break;

            case ClawState.MovingDown:
                if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse2) || rope.isWaiting()) && !isLocked) 
                {
                    StartCoroutine(CloseClaw());
                }
                break;

            case ClawState.MovingUp:
                if (rope.isWaiting()) 
                {
                    state = ClawState.Ready;
                }
                else if(isClosed && !isLocked && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse2)))
                {
                    StartCoroutine(OpenClaw());
                }
                break;        
        }

        //Debug.Log(isClosed);


        //if (Input.GetKeyDown(KeyCode.Space))
        //{

        //    //Debug.Log("CHANGE!!");
        //    lm = leftHinge.motor;
        //    lm.motorSpeed = -lm.motorSpeed;
        //    leftHinge.motor = lm;

        //    rm = rightHinge.motor;
        //    rm.motorSpeed = -rm.motorSpeed;
        //    rightHinge.motor = rm;
        //}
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
        state = ClawState.MovingUp;

        isClosed = true;
        isLocked = false;
    }

}