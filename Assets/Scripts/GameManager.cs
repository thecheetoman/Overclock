using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    // references
    public Transform player;
    public Fan[] fans;
    public CustomEmissiveMaterial[] extraRgbObjects;
    public TMP_Text corruptionText;
    public Image fadeImage;
    public float fadeDuration = 1f;

    // enemy type so that weights can be used to make enemiys spawn in at certain corruption levels
    [System.Serializable]
    public class enemyType
    {
        public GameObject prefab;
        public float weight = 1f;
        public float unlockAtPercent = 0f;
    }

    public enemyType[] enemyTypes;

    // survival config
    public float stepInterval = 15f;
    public float startPercent = 10f;
    public float percentPerStep = 10f;
    public float survivalPercent = 110f;
    public float survivalDuration = 60f;

    public float spawnsPerSecondAt100 = 1f;
    public float survivalSpawnsPerSecond = 6f;
    public float minSpawnRadius = 15f;
    
    // stop enemies from spawnign outside of the PC
    public Transform boundsPointA;
    public Transform boundsPointB;
    public int spawnAttempts = 30;
    public float maxSpawnRadius = 30f;
    public int maxEnemies = 20;

    // le fans =D
    public float fanRpmStart = 60f;
    public float fanRpmAt100 = 400f;
    public float fanRpmSurvival = 1200f;

    // seizure simulator config
    public float colorChangeIntervalStart = 4f;
    public float colorChangeIntervalEnd = 1.5f;
    public float hueDriftPerChange = 0.04f;
    public float intensityStart = 1f;
    public float intensityAt100 = 3f;
    public float intensitySurvival = 8f;
    public float transitionSpeedStart = 0.5f;
    public float transitionSpeedAt100 = 3f;
    public float transitionSpeedSurvival = 30f;
    public float survivalColorInterval = 0.12f;

    public UnityEvent onSurvivalStart;
    public UnityEvent onSurvivalComplete;
    // credits
    public GameObject credits;

    public float currentPercent { get; private set; }
    public bool inSurvivalPhase { get; private set; }

    private float stepTimer;
    private float spawnTimer;
    private float colorTimer;
    private float survivalTimer;
    private float hue;
    private bool finished;
    private bool isDying;
    private readonly List<GameObject> liveEnemies = new List<GameObject>();
    private bool canReturnToMenu;

    void Start()
    {
        Time.timeScale = 1f;
        currentPercent = startPercent;
        hue = Random.value;
        updateCorruptionText();
        updateFanSpeed();
        updateFanColor();
        StartCoroutine(fadeScreen(1f, 0f, 0f, false));
    }

    void Update()
    {
        if (finished) return;

        if (!inSurvivalPhase)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                stepTimer -= stepInterval;
                currentPercent += percentPerStep;

                if (currentPercent >= survivalPercent)
                {
                    currentPercent = survivalPercent;
                    beginSurvivalPhase();
                }
                updateCorruptionText();
                updateFanSpeed();
            }
        }
        else
        {
            survivalTimer += Time.deltaTime;
            if (survivalTimer >= survivalDuration)
            {
                finished = true;
                onSurvivalComplete.Invoke();
                StartCoroutine(winSequence());
                return;
            }
        }

        handleSpawning();
        fanColor();
        if (canReturnToMenu && Input.anyKeyDown)
        {
            canReturnToMenu = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene("Menu");
            return;
        }

    }

    public void onPlayerDeath()
    {
        if (isDying) return;
        isDying = true;
        finished = true;
        Time.timeScale = 0f;
        StartCoroutine(fadeScreen(0f, 1f, 0.5f, true));
    }


    IEnumerator fadeScreen(float startAlpha, float endAlpha, float delay, bool reloadAfter)
    {
        Color c = fadeImage.color;
        c.a = startAlpha;
        fadeImage.color = c;

        if (delay > 0f)
        {
            yield return new WaitForSecondsRealtime(delay);
        }

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;

        if (reloadAfter)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    
    IEnumerator winSequence()
    {
        Time.timeScale = 0f;
        yield return StartCoroutine(fadeScreen(0f, 1f, 0f, false));
        credits.SetActive(true);
        canReturnToMenu = true;
    }




    void updateCorruptionText()
    {
        corruptionText.text = "Corruption: " + Mathf.RoundToInt(currentPercent) + "%";
    }

    void beginSurvivalPhase()
    {
        inSurvivalPhase = true;
        survivalTimer = 0f;
        colorTimer = 0f;
        onSurvivalStart.Invoke();
    }

    float currentSpawnsPerSecond()
    {
        if (inSurvivalPhase) return survivalSpawnsPerSecond;
        return spawnsPerSecondAt100 * (currentPercent / 100f);
    }

    void handleSpawning()
    {
        if (enemyTypes.Length == 0) return;

        float rate = currentSpawnsPerSecond();
        if (rate <= 0f) return;

        float interval = 1f / rate;
        spawnTimer += Time.deltaTime;

        while (spawnTimer >= interval)
        {
            spawnTimer -= interval;
            spawnEnemy();
        }
    }

    void spawnEnemy()
    {
        if (maxEnemies > 0)
        {
            if (liveEnemies.Count >= maxEnemies) return;
        }

        GameObject prefab = chooseEnemy();

        if (!tryGetSpawnPosition(out Vector3 pos)) return;

        GameObject enemy = Instantiate(prefab, pos, Quaternion.identity);
        liveEnemies.Add(enemy);
    }

    bool tryGetSpawnPosition(out Vector3 pos)
    {
        pos = Vector3.zero;

        Vector3 a = boundsPointA.position;
        Vector3 b = boundsPointB.position;
        Vector3 min = Vector3.Min(a, b);
        Vector3 max = Vector3.Max(a, b);

        for (int i = 0; i < spawnAttempts; i++)
        {
            Vector3 candidate = new Vector3(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y),
                Random.Range(min.z, max.z));

            Vector3 flat = candidate - player.position;
            flat.y = 0f;
            if (flat.magnitude >= minSpawnRadius)
            {
                pos = candidate;
                return true;
            }
        }
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 a = boundsPointA.position;
        Vector3 b = boundsPointB.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((a + b) * 0.5f, new Vector3(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y), Mathf.Abs(a.z - b.z)));

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, minSpawnRadius);
    }

    GameObject chooseEnemy()
    {
        float total = 0f;
        foreach (enemyType t in enemyTypes)
            if (currentPercent >= t.unlockAtPercent)
                total += Mathf.Max(0f, t.weight);

        if (total <= 0f) return null;

        float roll = Random.Range(0f, total);
        foreach (enemyType t in enemyTypes)
        {
            if (currentPercent < t.unlockAtPercent) continue;
            roll -= Mathf.Max(0f, t.weight);
            if (roll <= 0f) return t.prefab;
        }
        return null;
    }

    float progress()
    {
        return Mathf.InverseLerp(startPercent, 100f, Mathf.Min(currentPercent, 100f));
    }

    void updateFanSpeed()
    {
        float rpm;
        if (inSurvivalPhase)
            rpm = fanRpmSurvival;
        else
            rpm = Mathf.Lerp(fanRpmStart, fanRpmAt100, progress());

        foreach (Fan fan in fans)
            fan.fanRpm = rpm;
    }

    void fanColor()
    {
        colorTimer += Time.deltaTime;

        float interval = inSurvivalPhase
            ? survivalColorInterval
            : Mathf.Lerp(colorChangeIntervalStart, colorChangeIntervalEnd, progress());

        if (colorTimer >= interval)
        {
            colorTimer = 0f;
            updateFanColor();
        }
    }

    void updateFanColor()
    {
        float p = progress();
        float intensity, transition;
        Color main, emissive;

        if (inSurvivalPhase)
        {
            intensity = intensitySurvival;
            transition = transitionSpeedSurvival;
            main = Color.HSVToRGB(Random.value, 1f, 1f);
            emissive = Color.HSVToRGB(Random.value, 1f, 1f);
        }
        else
        {
            hue = Mathf.Repeat(hue + hueDriftPerChange, 1f);
            float sat = Mathf.Lerp(0.35f, 0.8f, p);
            float val = Mathf.Lerp(0.6f, 0.95f, p);
            intensity = Mathf.Lerp(intensityStart, intensityAt100, p);
            transition = Mathf.Lerp(transitionSpeedStart, transitionSpeedAt100, p);
            main = Color.HSVToRGB(hue, sat, val);
            emissive = Color.HSVToRGB(Mathf.Repeat(hue + 0.05f, 1f), sat, val);
        }

        int mr = Mathf.RoundToInt(main.r * 255f);
        int mg = Mathf.RoundToInt(main.g * 255f);
        int mb = Mathf.RoundToInt(main.b * 255f);
        int er = Mathf.RoundToInt(emissive.r * 255f);
        int eg = Mathf.RoundToInt(emissive.g * 255f);
        int eb = Mathf.RoundToInt(emissive.b * 255f);

        foreach (Fan fan in fans)
        {
            fan.setFanRGB(mr, mg, mb, er, eg, eb, intensity, transition);
        }

        foreach (CustomEmissiveMaterial rgb in extraRgbObjects)
        {
            rgb.setRGB(mr, mg, mb, er, eg, eb, intensity, transition);
        }
    }
}
