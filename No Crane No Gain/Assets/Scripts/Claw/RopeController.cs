using UnityEngine;
using UnityEngine.InputSystem.Utilities;

public class RopeController : MonoBehaviour
{
    [SerializeField] private float ropeVelocity = 1f;

    public float RopeVelocity {
        get { 
            return RopeVelocity; 
        }
        set {
            if (value > 0)
            {
                RopeVelocity = value;
            }
         }
    }

    [Header("RopeLimits")]
    [SerializeField] public float minDistance = 0.6f;
    [SerializeField] public float maxDistance = 10f;

    [HideInInspector] public DistanceJoint2D distanceJoint;

    public enum RopeState
    {
        WAITING, 
        GOING_UP, 
        GOING_DOWN
    }

    private RopeState state = RopeState.WAITING;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        distanceJoint = GetComponent<DistanceJoint2D>();
    }

   
    void FixedUpdate()
    {
       

        switch (state) { 
            case RopeState.GOING_UP:
                if (distanceJoint.distance > minDistance)
                    distanceJoint.distance -= ropeVelocity * Time.fixedDeltaTime;
                else
                {
                    distanceJoint.distance = minDistance;
                    state = RopeState.WAITING;
                }
                break;
            case RopeState.GOING_DOWN:
                if (distanceJoint.distance < maxDistance)
                    distanceJoint.distance += ropeVelocity * Time.fixedDeltaTime;
                else
                {
                    distanceJoint.distance = maxDistance;
                    state = RopeState.WAITING;
                }
                break;
        }

    }

    public void ResetRope()
    {
        distanceJoint.distance = minDistance;
        state = RopeState.WAITING;
    }

    public void ropeDown() 
    {
        if(isWaiting())
            state = RopeState.GOING_DOWN;
    }

    public void ropeUp() 
    {
        if(isWaiting())
            state = RopeState.GOING_UP;
    }

    public void stopRope() { 
        state = RopeState.WAITING;
    }

    public bool isWaiting() {
        return state == RopeState.WAITING;
    }

    public RopeState getCurrentState() {
        return state;
    }
}
