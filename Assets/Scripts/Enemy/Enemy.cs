using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int initialHealth = 10;
    public float deathDelay = 2.0f;
    public string targetMaterialName = "EBloom";
    public List<Renderer> fadeRenderers = new List<Renderer>();

    private int health;
    private bool isDead;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        health = initialHealth;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Bullet")) return;

        health--;
        if (health <= 0)
        {
            isDead = true;
            SendMessage("thisDied", SendMessageOptions.DontRequireReceiver);
            Debug.Log("Died");
            StartCoroutine(FadeEBloomToBlack(deathDelay));
            Destroy(gameObject, deathDelay);
        }
    }

    private IEnumerator FadeEBloomToBlack(float duration)
    {
        var targets = new List<(Material mat, int colorProp, Color startColor, bool hasEmission, Color startEmission)>();

        foreach (Renderer r in fadeRenderers)
        {
            if (r == null) continue;

            // uh basically fade to black after death
            Material[] mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material m = mats[i];
                if (m == null) continue;

                string cleanName = m.name.Replace(" (Instance)", "");
                if (cleanName != targetMaterialName) continue;

                int colorProp = m.HasProperty(BaseColorId) ? BaseColorId :
                                m.HasProperty(ColorId) ? ColorId : -1;

                Color startColor = colorProp != -1 ? m.GetColor(colorProp) : Color.black;
                bool hasEmission = m.HasProperty(EmissionColorId);
                Color startEmission = hasEmission ? m.GetColor(EmissionColorId) : Color.black;

                if (hasEmission) m.EnableKeyword("_EMISSION");

                targets.Add((m, colorProp, startColor, hasEmission, startEmission));
            }
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

            for (int i = 0; i < targets.Count; i++)
            {
                var item = targets[i];
                if (item.colorProp != -1)
                {
                    Color c = Color.Lerp(item.startColor, Color.black, t);
                    c.a = item.startColor.a;
                    item.mat.SetColor(item.colorProp, c);
                }

                if (item.hasEmission)
                {
                    item.mat.SetColor(EmissionColorId, Color.Lerp(item.startEmission, Color.black, t));
                }
            }

            yield return null;
        }
    }

    public bool isEnemyDead()
    {
        return isDead;
    }
}
