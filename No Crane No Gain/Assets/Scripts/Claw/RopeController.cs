using UnityEngine;

public class RopeController : MonoBehaviour
{
    [SerializeField] private float ropeVelocity = 1f;

    [Header("RopeLimits")]
    [SerializeField] private float minDistance = 0.6f;
    [SerializeField] private float maxDistance = 10f;

    private float yInput;
    private DistanceJoint2D distanceJoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        distanceJoint = GetComponent<DistanceJoint2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        yInput = -Input.GetAxis("Vertical");
        float distance = distanceJoint.distance;

        distance += yInput * ropeVelocity * Time.fixedDeltaTime;

        if (distance > maxDistance) { distance = maxDistance; }
        else if (distance < minDistance) { distance = minDistance; }

        distanceJoint.distance = distance;
    }
}
