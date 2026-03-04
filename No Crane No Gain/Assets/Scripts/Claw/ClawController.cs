using UnityEngine;

public class ClawController : MonoBehaviour
{
    [SerializeField] private HingeJoint2D leftHinge, rightHinge;

    private JointMotor2D lm, rm;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            //Debug.Log("CHANGE!!");
            lm = leftHinge.motor;
            lm.motorSpeed = -lm.motorSpeed;
            leftHinge.motor = lm;

            rm = rightHinge.motor;
            rm.motorSpeed = -rm.motorSpeed;
            rightHinge.motor = rm;
        }
    }

}