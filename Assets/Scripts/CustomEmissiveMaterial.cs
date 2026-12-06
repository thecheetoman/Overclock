using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomEmissiveMaterial : MonoBehaviour
{
    // get correct material index, default to 0
    public int materialIndex = 0;
    // hold the rgb of the actual material
    private int red = 255;
    private int green = 255;
    private int blue = 255;
    
    //customizable emissive properties for fanciness
    private int emissiveRed = 255;
    private int emissiveGreen = 255;
    private int emissiveBlue = 255;
    private float emissionIntensity = 2.0f;

    private float transitionSpeed = 1.0f;
    
    //get the renderer on the object that this script is attached to
    private Renderer objRenderer;
    private Material material;
    
    // hold current values
    private Color currentBaseColor;
    private Color currentEmissionColor;
    
    // workaround to drop bloom effect intensity and still get light inside the PC
    private Light lightE;
    public float lightMultiplier = 1.0f;
    
    // since im a lazy goon the script auto creates and references the light as a gameobject, useful if the center of the gameobject is not where the light should be.
    #if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        
        lightE = GetComponentInChildren<Light>();

        // create
        if (lightE == null)
        {
            GameObject childObj = new GameObject("light");
            childObj.transform.SetParent(this.transform);
            childObj.transform.localPosition = Vector3.zero;
            childObj.transform.localRotation = Quaternion.identity;

            lightE = childObj.AddComponent<Light>();
        }
    }
    #endif
    
    // Start is called before the first frame update
    void Start()
    {
        lightE = GetComponentInChildren<Light>();
        // get objectrenderer and the material 
        objRenderer = GetComponent<Renderer>();
        material = objRenderer.materials[materialIndex];
        //enable emission
        material.EnableKeyword("_EMISSION");
        currentBaseColor = getTargetBaseColor();
        currentEmissionColor = getTargetEmissiveColor();
        applyColor(currentBaseColor, currentEmissionColor);
    }
    // method to get the current target color of the object so scripts can dynamically change the color and it will auto update
    private Color getTargetBaseColor()
    {
        return new Color32((byte)red,  (byte)green, (byte)blue, 255);
    }
    // same thing as above except for getting emissive color
    private Color getTargetEmissiveColor()
    {
        // multiply the emissive color by intensity since thats lowk important
        Color emissive = new Color32((byte)emissiveRed, (byte)emissiveGreen, (byte)emissiveBlue, 255);
        return emissive * emissionIntensity;
    }
    // method to apply the color
    private void applyColor(Color baseColor, Color emissiveColor)
    {
        material.SetColor("_BaseColor", baseColor);
        material.SetColor("_EmissionColor", emissiveColor);
        lightE.color = emissiveColor;
        lightE.intensity = emissionIntensity * lightMultiplier;
    }
    void Update()
    {
        Color targetBase = getTargetBaseColor();
        Color targetEmissive = getTargetEmissiveColor();

        // Smoothly interpolate current colors toward target colors
        float step = transitionSpeed * Time.deltaTime;
        currentBaseColor = Color.Lerp(currentBaseColor, targetBase, step);
        currentEmissionColor = Color.Lerp(currentEmissionColor, targetEmissive, step);

        applyColor(currentBaseColor, currentEmissionColor);
    }

    public void setRGB(int newRed, int newGreen, int newBlue, int newERed, int newEGreen, int newEBlue,
        float newIntensity, float newTransitionSpeed)

    {
        // set new values and clamp properly
        red = Mathf.Clamp(newRed, 0, 255);
        green = Mathf.Clamp(newGreen, 0, 255);
        blue = Mathf.Clamp(newBlue, 0, 255);
        emissiveRed = Mathf.Clamp(newERed, 0, 255);
        emissiveGreen = Mathf.Clamp(newEGreen, 0, 255);
        emissiveBlue = Mathf.Clamp(newEBlue, 0, 255);
        emissionIntensity = newIntensity;
        transitionSpeed = newTransitionSpeed;
    }
}
