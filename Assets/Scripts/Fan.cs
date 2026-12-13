using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    public float fanRpm = 60;

    public GameObject fanMesh;
    
    // just incase blender messed up transofrms
    public Vector3 rotationAxis = Vector3.up;

    public CustomEmissiveMaterial fanRGB;       
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fanMesh.transform.Rotate(rotationAxis, fanRpm * Time.deltaTime * -1);
    }

    public void setFanRGB(int newRed, int newGreen, int newBlue, int newERed, int newEGreen, int newEBlue,
        float newIntensity, float newTransitionSpeed)
    {
        fanRGB.setRGB(newRed, newGreen, newBlue, newERed, newEGreen, newEBlue, newIntensity, newTransitionSpeed);
    }
}
