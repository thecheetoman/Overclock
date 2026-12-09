using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDasherMovement : MonoBehaviour
{
    // different movement style that works like this:
    // 1. enemy stays in place, rotates to look at the player
    // 2. every x seconds it will dash
    // 3. cycle repeats until killed
    public float dashForce = 25f;
    public float dashInterval = 3f;
    public float rotationSpeed = 720f;
    public float brakeDrag = 8f;
    
    private Transform player;
    private Rigidbody rb;
    private Quaternion targetRotation = Quaternion.identity;
    private float nextDashTime = 0f;
    private bool alive = true;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        targetRotation = transform.rotation;
    }
    // Start is called before the first frame update
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        player = playerObj.transform;
        // time for dash timing
        nextDashTime = Time.time + dashInterval;
    }

    void Update()
    {
        if (alive)
        {
            // enemy and player position without y value since sometimes y value can get messed up(fish)
            Vector3 flatEnemyPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatPlayerPos = new Vector3(player.position.x, 0f, player.position.z);
            // basic direction that it needs to aim at, no need to do trig or anything since lookrotation exists
            Vector3 directionToPlayer = flatPlayerPos - flatEnemyPos;
            // make sure the player isnt touching otherwise, helicotper 
            if (directionToPlayer.sqrMagnitude > 0.001f)
            {
                // quaternions are interesting
                Vector3 flatDirection = directionToPlayer.normalized;
                targetRotation = Quaternion.LookRotation(flatDirection, Vector3.up);

                if (Time.time >= nextDashTime)
                {
                    nextDashTime = Time.time + dashInterval;
                    rb.MoveRotation(targetRotation);
                    rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
                    rb.AddForce(flatDirection * dashForce, ForceMode.Impulse);
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (alive)
        {
            // rotate and start with zero velocity, otherwise helicoopter
            rb.angularVelocity = Vector3.zero;
            Quaternion nextRotation = Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
            rb.MoveRotation(nextRotation.normalized);

            // uh so stop, yk?
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            if (flatVel.sqrMagnitude > 0.01f)
            {
                rb.AddForce(-flatVel * brakeDrag, ForceMode.Acceleration);
            }
        }
    }


    void thisDied()
    {
        alive = false;
    }
}