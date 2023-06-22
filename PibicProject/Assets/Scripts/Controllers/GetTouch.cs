using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetTouch : MonoBehaviour
{
    public GameObject touchController;

    public string nomeDoScriptParaDesativar;


    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
        {
            HandleInput(Input.touches[0].position);
        }

        if (Input.GetMouseButtonDown(0))
        {
            HandleInput(Input.mousePosition);
        }
    }

    void HandleInput(Vector2 inputPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(inputPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform.CompareTag("box"))
            {
                Color newColor = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f));
                hit.collider.GetComponent<MeshRenderer>().material.color = newColor;
                ControllersPanels.instance.openPanel();
                touchController.SetActive(false);
                DesativarScript();
            }
        }
    }

    public void DesativarScript()
    {
        MonoBehaviour[] scriptsEncontrados = FindObjectsOfType<MonoBehaviour>();
        foreach (MonoBehaviour script in scriptsEncontrados)
        {
            if (script.GetType().Name == nomeDoScriptParaDesativar)
            {
                script.enabled = false;
                break;
            }
        }
    }
}
