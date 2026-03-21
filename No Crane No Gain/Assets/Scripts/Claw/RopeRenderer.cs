using UnityEngine;

public class RopeRenderer : MonoBehaviour
{
    [SerializeField] private Transform trolleyTransform, anchorTransform;

    private LineRenderer lineRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //lineRenderer.SetPosition(0, trolleyTransform.position);
        lineRenderer.SetPosition(1, anchorTransform.position);
    }

    public void setTrolleyPosition(Vector3 pos)
    {
        lineRenderer.SetPosition(0, pos);
    }
}
