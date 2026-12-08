using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    private Transform playerRef;

    private Transform camTransform;
    
    public float sideSideTolerance = 6f;
    
    private float zVelocity = 0f;
    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerRef = player.gameObject.transform;
        camTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void LateUpdate()
    {

        float currentZ = camTransform.position.z;
        float targetZ = currentZ;
        float difference = currentZ - playerRef.position.z;

        // find which side the player is on and subtrack tolerance for a new z value to lerp camera to
        if (difference > sideSideTolerance)
        {
            targetZ = playerRef.position.z + sideSideTolerance;
        }
        else if (difference < -sideSideTolerance)
        {
            targetZ = playerRef.position.z - sideSideTolerance;
        }

        // larp(lerp to the new point)
        Vector3 pos = camTransform.position;
        pos.z = Mathf.SmoothDamp(currentZ, targetZ, ref zVelocity, 0.25f);
        camTransform.position = pos;
    }
}
