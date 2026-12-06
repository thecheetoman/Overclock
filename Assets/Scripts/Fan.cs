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
}
