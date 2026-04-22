using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class SwordVFXFadeFix : MonoBehaviour
{
    public VisualEffect swordVFX;

    public string alphaClip = "Alfa Clipping";
    public string color = "Color";

    [Header("Fade")]
    public float fadeDuration = 1.0f;

    [Header("VFX Values")]
    public float enabledAlphaClip = 0.05f;
    public float disabledAlphaClip = 3.0f;

    [Header("Color ")]
    [ColorUsage(true, true)]
    public Color enabledColor = new Color(3f, 1.5f, 0.2f, 1f); // HDR

    [ColorUsage(true, true)]
    public Color disabledColor = new Color(0f, 0f, 0f, 0f);

    [Header("Light ")]
    public Light swordLight; 
    public float enabledLightIntensity = 5f; // Максимальная интенсивность света
    public float disabledLightIntensity = 0f; // Интенсивность выключенного света

    private bool isOn = true;
    private bool isBusy = false;

    private void Start()
    {
        if (swordVFX == null)
            swordVFX = GetComponent<VisualEffect>();

        swordVFX.SetFloat(alphaClip, enabledAlphaClip);
        swordVFX.SetVector4(color, enabledColor);
        swordVFX.Play();

        // Инициализация света при старте
        if (swordLight != null)
        {
            swordLight.intensity = enabledLightIntensity;
            swordLight.enabled = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isBusy)
        {
            if (isOn)
                StartCoroutine(FadeOut());
            else
                StartCoroutine(FadeIn());
        }
    }

    private IEnumerator FadeOut()
    {
        isBusy = true;

        float startAlphaClip = swordVFX.GetFloat(alphaClip);
        Vector4 startColor = swordVFX.GetVector4(color);
        
        // Получаем текущую интенсивность света
        float startLightIntensity = swordLight != null ? swordLight.intensity : 0f;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = time / fadeDuration;

            float alphaClip = Mathf.Lerp(startAlphaClip, disabledAlphaClip, t);
            Vector4 color = Vector4.Lerp(startColor, (Vector4)disabledColor, t);

            swordVFX.SetFloat(this.alphaClip, alphaClip);
            swordVFX.SetVector4(this.color, color);

            // Плавно уменьшаем яркость света
            if (swordLight != null)
                swordLight.intensity = Mathf.Lerp(startLightIntensity, disabledLightIntensity, t);

            yield return null;
        }

        swordVFX.SetFloat(alphaClip, disabledAlphaClip);
        swordVFX.SetVector4(color, disabledColor);
        swordVFX.Stop();

        // Полностью выключаем свет в конце (опционально отключаем компонент для оптимизации)
        if (swordLight != null)
        {
            swordLight.intensity = disabledLightIntensity;
            swordLight.enabled = false;
        }

        isOn = false;
        isBusy = false;
    }

    private IEnumerator FadeIn()
    {
        isBusy = true;

        swordVFX.Play();
        
        // Включаем компонент света перед началом fade-in
        if (swordLight != null) 
            swordLight.enabled = true;

        float startAlphaClip = swordVFX.GetFloat(alphaClip);
        Vector4 startColor = swordVFX.GetVector4(color);
        
        // Получаем текущую интенсивность света
        float startLightIntensity = swordLight != null ? swordLight.intensity : 0f;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = time / fadeDuration;

            float alphaClip = Mathf.Lerp(startAlphaClip, enabledAlphaClip, t);
            Vector4 color = Vector4.Lerp(startColor, (Vector4)enabledColor, t);

            swordVFX.SetFloat(this.alphaClip, alphaClip);
            swordVFX.SetVector4(this.color, color);

            // Плавно увеличиваем яркость света
            if (swordLight != null)
                swordLight.intensity = Mathf.Lerp(startLightIntensity, enabledLightIntensity, t);

            yield return null;
        }

        swordVFX.SetFloat(alphaClip, enabledAlphaClip);
        swordVFX.SetVector4(color, enabledColor);
        
        // Гарантируем, что свет установился на максимальное значение
        if (swordLight != null)
            swordLight.intensity = enabledLightIntensity;

        isOn = true;
        isBusy = false;
    }
}