
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private enum LookType { Direct, Inverted }
    private Vector3 lookAtDirection;
    [SerializeField] private LookType lookType;
    [SerializeField] Camera cam;
    [SerializeField] private bool constantRefresh;
    private void OnEnable()
    {
        cam = Camera.main;
        if (!constantRefresh)
        {
            switch (lookType)
            {
                case LookType.Inverted:
                    lookAtDirection = cam.transform.forward;
                    break;
                case LookType.Direct:
                    lookAtDirection = -cam.transform.forward;
                    break;
            }

            transform.forward = lookAtDirection;
            this.enabled = false;
        }
    }

    public void SetConstantUpdate(bool value)
    {
        constantRefresh = value;
        this.enabled = true;
    }
    private void Update()
    {
        if (!constantRefresh) return;
        if (cam == null) return;
        
        switch (lookType)
        {
            case LookType.Inverted:
                lookAtDirection = cam.transform.forward;
                break;
            case LookType.Direct:
                lookAtDirection = -cam.transform.forward;
                break;
        }
        transform.forward = Vector3.Lerp(transform.forward, lookAtDirection, Time.deltaTime * 6f);
    }

    
}