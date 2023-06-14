using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawLines : MonoBehaviour
{

    public Camera cam = null;
    public LineRenderer lineRenderer = null;

    private Vector3 mousePos;
    private Vector3 pos;
    private Vector3 previousPos;

    public List<Vector3> linePositions = new List<Vector3>();
    public float minimumDistance = 0.05f;
    public float distance = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousePos = Input.mousePosition;
            mousePos.z = 10; 
            pos = cam.ScreenToWorldPoint(mousePos);
            previousPos = pos;
            linePositions.Add(pos);
        }
        else
            if (Input.GetMouseButtonDown(0))
        {
            mousePos = Input.mousePosition;
            mousePos.z = 10;
            pos = cam.ScreenToWorldPoint(mousePos);
            distance = Vector3.Distance(pos, previousPos);
            if (distance >= minimumDistance)
            {
                previousPos = pos;
                linePositions.Add(pos);
                lineRenderer.positionCount = linePositions.Count;
                lineRenderer.SetPositions(linePositions.ToArray());
            }

        }
    }
}
