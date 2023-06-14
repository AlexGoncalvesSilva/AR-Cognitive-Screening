using System.Collections.Generic;
using UnityEngine;

public class DrawingGame : MonoBehaviour
{
    public GameObject linePrefab;
    public Material lineMaterial;
    public float lineWidth = 0.1f;

    private LineRenderer currentLine;
    private List<Vector3> linePoints = new List<Vector3>();

    private void Start()
    {
        lineMaterial = new Material(Shader.Find("Sprites/Default"));
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CreateNewLine();
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;

            if (!linePoints.Contains(mousePosition))
            {
                linePoints.Add(mousePosition);
                currentLine.positionCount = linePoints.Count;
                currentLine.SetPosition(linePoints.Count - 1, mousePosition);
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            FinishLine();
        }
    }

    private void CreateNewLine()
    {
        GameObject lineObject = new GameObject("Line");
        currentLine = lineObject.AddComponent<LineRenderer>();

        currentLine.material = lineMaterial;
        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;
        currentLine.useWorldSpace = true;

        linePoints.Clear();
    }

    private void FinishLine()
    {
        currentLine = null;
    }
}