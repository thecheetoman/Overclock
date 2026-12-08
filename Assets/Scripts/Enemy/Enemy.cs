using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int initialHealth = 10;
    private int health;
    
    void Awake()
    {
        health = initialHealth;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            health--;
            if (health <= 0)
            {
                // send thisDied to all other scripts attach and dont spontaneously combust if it doesnt exist
                SendMessage("thisDied", SendMessageOptions.DontRequireReceiver);
                Debug.Log("Died");
                Destroy(gameObject, 2.0f);
            }
        }
    }
}
