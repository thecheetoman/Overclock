using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LivesIndicator : MonoBehaviour
{
    public List<GameObject> livesIndicators = new List<GameObject>();

    public Player thePlayer;
    public TextMeshPro livesText;
    
    private int lastHealth = -1;

    // Update is called once per frame
    void Update()
    {
        // only ask the player for their health value if it changed fgrom the last one
        int currentHealth = thePlayer.getHealth();
        if (currentHealth == lastHealth) return;

        lastHealth = currentHealth;
        livesText.SetText("Cores left: " + currentHealth);

        for (int i = 0; i < livesIndicators.Count; i++)
        {
            if (livesIndicators[i] != null)
            {
                livesIndicators[i].SetActive(i < currentHealth);
            }
        }
    }
}
