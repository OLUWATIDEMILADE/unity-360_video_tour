using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ButtonTransition : MonoBehaviour
{
    [Header("360 Images")]
    public Material[] skyboxMaterials; // Assign your 360° skybox materials in the Inspector
    private int currentIndex = 0;

    [Header("Fade Settings")]
    public Material fadeSphereMat; // Assign material used on the inward-facing fade sphere
    public float fadeDuration = 1f;

    private bool isTransitioning = false;

    void Start()
    {
        // Force fade sphere to fully opaque at the start
        if (fadeSphereMat != null)
        {
            Color c = fadeSphereMat.color;
            c.a = 1f;
            fadeSphereMat.color = c;
        }

        // Then fade to transparent so user can see first skybox
        StartCoroutine(FadeInAtStart());
    }

    private IEnumerator FadeInAtStart()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetSphereAlpha(1f - Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }
        SetSphereAlpha(0f);
    }

    public void NextImage()
    {
        if (!isTransitioning)
        {
            currentIndex = (currentIndex + 1) % skyboxMaterials.Length;
            StartCoroutine(TransitionToSkybox(skyboxMaterials[currentIndex]));
        }
    }

    public void PreviousImage()
    {
        if (!isTransitioning)
        {
            currentIndex = (currentIndex - 1 + skyboxMaterials.Length) % skyboxMaterials.Length;
            StartCoroutine(TransitionToSkybox(skyboxMaterials[currentIndex]));
        }
    }

    private IEnumerator TransitionToSkybox(Material targetSkybox)
    {
        isTransitioning = true;

        // Fade Out
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetSphereAlpha(Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }

        // Swap image
        RenderSettings.skybox = targetSkybox;
        DynamicGI.UpdateEnvironment();

        // Fade In
        t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetSphereAlpha(1f - Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }

        SetSphereAlpha(0f);
        isTransitioning = false;
    }

    private void SetSphereAlpha(float alpha)
    {
        if (fadeSphereMat != null)
        {
            Color c = fadeSphereMat.color;
            c.a = alpha;
            fadeSphereMat.color = c;
        }
    }
}