using UnityEngine;

public class RopeController : MonoBehaviour
{
    [SerializeField] private float ropeVelocity = 1f;

    public float RoapVelocity {
        get { 
            return RoapVelocity; 
        }
        set {
            if (value > 0)
            {
                RoapVelocity = value;
            }
         }
    }

    [Header("RopeLimits")]
    [SerializeField] private float minDistance = 0.6f;
    [SerializeField] private float maxDistance = 10f;

    private float yInput;
    private DistanceJoint2D distanceJoint;

    public enum RopeState
    {
        Waiting, GoingUp, GoingDown
    }

    private RopeState state = RopeState.Waiting;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        distanceJoint = GetComponent<DistanceJoint2D>();
    }
    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.S)) { ropeDown(); }
        //else if (Input.GetKeyDown(KeyCode.W)) { ropeUp(); }
        //Debug.Log(isWaiting());

    }
    void FixedUpdate()
    {
       

        switch (state) { 
            case RopeState.GoingUp:
                if (distanceJoint.distance > minDistance)
                    distanceJoint.distance -= ropeVelocity * Time.fixedDeltaTime;
                else
                {
                    distanceJoint.distance = minDistance;
                    state = RopeState.Waiting;
                }
                break;
            case RopeState.GoingDown:
                if (distanceJoint.distance < maxDistance)
                    distanceJoint.distance += ropeVelocity * Time.fixedDeltaTime;
                else
                {
                    distanceJoint.distance = maxDistance;
                    state = RopeState.Waiting;
                }
                break;
        }

        //yInput = -Input.GetAxis("Vertical");
        //float distance = distanceJoint.distance;

        //distance += yInput * ropeVelocity * Time.fixedDeltaTime;

        //if (distance > maxDistance) { distance = maxDistance; }
        //else if (distance < minDistance) { distance = minDistance; }

        //distanceJoint.distance = distance;
    }

    public void ropeDown() 
    {
        if(isWaiting())
            state = RopeState.GoingDown;
    }

    public void ropeUp() 
    {
        if(isWaiting())
            state = RopeState.GoingUp;
    }

    public void stopRope() { 
        state = RopeState.Waiting;
    }

    public bool isWaiting() {
        return state == RopeState.Waiting;
    }
}
