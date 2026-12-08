using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class EnemySimpleMovement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float stoppingDistance = 1.5f;
    
    private Transform player;

    private Rigidbody rb;

    private Vector3 moveDirection;

    private bool alive = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called before the first frame update
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        player = playerObj.transform;
    }

    // Update is called once per frame
    void Update()
    {
        // maybe integrate this stopping distance thing into a long form attack?
        Vector3 flatEnemyPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatPlayerPos = new Vector3(player.position.x, 0f, player.position.z);
        Vector3 directionToPlayer = flatPlayerPos - flatEnemyPos;

        if (directionToPlayer.magnitude > stoppingDistance)
        {
            moveDirection = directionToPlayer.normalized;
        }
        else
        {
            moveDirection = Vector3.zero;
        }
    }
    private void FixedUpdate()
    {
        if (alive)
        {
            if (moveDirection != Vector3.zero)
            {
                rb.AddForce(moveDirection * moveSpeed, ForceMode.Force);
            }
            else
            {
                // add force but dont sent teh enemy going in orbits around the player
                Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
                rb.AddForce(-flatVel * 10f, ForceMode.Acceleration);
            }
        }
        else
        {
            // no velocity if dead
            rb.velocity = Vector3.zero;
        }
    }

    void thisDied()
    {
        alive = false;
    }
}
