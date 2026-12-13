using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Image fadeImage;
    public string gameSceneName;

    void Start()
    {
        StartCoroutine(fadeScreen(1f, 0f, false, false));
    }
    
    IEnumerator fadeScreen(float startAlpha, float endAlpha, bool loadGameAfter, bool quitAfter)
    {
        float timer = 0f;
        Color c = fadeImage.color;
        c.a = startAlpha;
        fadeImage.color = c;

        while (timer < 0.5f)
        {
            timer += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, timer / 0.5f);
            fadeImage.color = c;
            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;

        if (loadGameAfter)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameSceneName);
        }

        if (quitAfter)
        {
            Application.Quit();
        }
    }

    public void playGame()
    {
        Debug.Log("hi");
        StartCoroutine(fadeScreen(0f, 1f, true, false));
    }

    public void quitGame()
    {
        Debug.Log("hi");
        StartCoroutine(fadeScreen(0f, 1f, false, true));
    }
}