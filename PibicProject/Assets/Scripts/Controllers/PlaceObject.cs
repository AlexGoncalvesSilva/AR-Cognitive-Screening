using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using EnhanceTouch = UnityEngine.InputSystem.EnhancedTouch;


[RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager))]
public class PlaceObject : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab;

    private ARRaycastManager aRRaycastManager;
    private ARPlaneManager aRPlaneManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    public string nomeDoScriptParaDesativar;

    private void Awake()
    {
        aRRaycastManager= GetComponent<ARRaycastManager>();
        aRPlaneManager= GetComponent<ARPlaneManager>();
    }

    private void OnEnable()
    {
        EnhanceTouch.TouchSimulation.Enable();
        EnhanceTouch.EnhancedTouchSupport.Enable();
        EnhanceTouch.Touch.onFingerDown += FingerDown;
    }

    private void OnDisable()
    {
        EnhanceTouch.TouchSimulation.Disable();
        EnhanceTouch.EnhancedTouchSupport.Disable();
        EnhanceTouch.Touch.onFingerDown -= FingerDown;
    }

    private void FingerDown(EnhanceTouch.Finger finger)
    {
        if (finger.index != 0)
        {
            return;
        }
        if (aRRaycastManager.Raycast(finger.currentTouch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            foreach(ARRaycastHit hit in hits)
            {
                Pose pose = hit.pose;
                GameObject obj = Instantiate(prefab, pose.position, pose.rotation);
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
