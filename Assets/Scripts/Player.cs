using System;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveForce = 20f;
    public float rotationSpeed = 720f;

    private Vector2 movement;
    private Rigidbody rb;
    private Quaternion targetRotation = Quaternion.identity;
    private Camera mainCam;
    
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireInterval = 0.25f;

    private float nextFireTime = 0f;
    
    public List<Mesh> damageMeshes = new List<Mesh>();
    private int health = 4;
    public MeshFilter cpuTopMesh;

    
    // so you can actually die
    public GameManager currentGameManager;

    public float damageCooldown = 0.25f;
    private float nextDamageTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCam = Camera.main;
        targetRotation = transform.rotation;

        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void FixedUpdate()
    {
        // movmenta based on vworld transform
        Vector3 worldDirection = new Vector3(movement.x, 0f, movement.y);
        rb.AddForce(worldDirection * moveForce, ForceMode.Force);

        // rotate to cursor found rotation + offset
        rb.angularVelocity = Vector3.zero;
        Quaternion nextRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation, 
            rotationSpeed * Time.fixedDeltaTime
            ); 
        rb.MoveRotation(nextRotation.normalized);
    }

    void Update()
    {
        movement = Vector2.zero;
        if (Input.GetKey(KeyCode.D)) movement.y += 1f;
        if (Input.GetKey(KeyCode.A)) movement.y += -1f;
        if (Input.GetKey(KeyCode.S)) movement.x += 1f;
        if (Input.GetKey(KeyCode.W)) movement.x += -1f;
        movement = movement.normalized;
        // cease movement if dead
        if (health <= 0) return;
        // ray castinggggg from the cam to the mouse pos on the plane
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 lookDirection = hitPoint - transform.position;
            lookDirection.y = 0f;

            // simple deadzone
            if (lookDirection.sqrMagnitude > 0.04f)
            {
                targetRotation = Quaternion.LookRotation(lookDirection) * Quaternion.Euler(0f, 90f, 0f);

            }
        }
        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.LeftShift)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireInterval;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // make sure that the player cannoit get jumped and insta killed
        if (!collision.gameObject.CompareTag("Enemy")) return;
        if (Time.time < nextDamageTime) return;
        if (collision.gameObject.TryGetComponent(out Enemy script) && script.isEnemyDead()) return;

        nextDamageTime = Time.time + damageCooldown;
        health = Mathf.Max(0, health - 1);

        if (health > 0 && health - 1 < damageMeshes.Count)
        {
            cpuTopMesh.mesh = damageMeshes[health - 1];
        }

        if (health <= 0)
        {
            currentGameManager.onPlayerDeath();
        }
    }


    public int getHealth()
    {
        return health;
    }
}
