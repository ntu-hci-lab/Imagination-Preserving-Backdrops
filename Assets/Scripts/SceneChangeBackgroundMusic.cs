using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]

public class SceneChangeBackgroundMusic : MonoBehaviour, EyeInteractable
{
    [SerializeField]
    private AnimationCurve easing = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public float transitionDuration = 2f;
    public Material skybox;
    private bool change = false;
    public PageChange HighLowSetting;
    public Texture HighFirstImage;
    public float HighFirstRotate = 0;
    public Texture HighSecondImage;
    public float HighSecondRotate = 0;
    public Texture LowFirstImage;
    public float LowFirstRotate = 0;
    public Texture LowSecondImage;
    public float LowSecondRotate = 0;
    public int index;
    public float volume = 0.5f;
    public GameObject Controller;
    private SoundPlaylistManager playlist;
    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;

    void Start()
    {
        playlist = Controller.GetComponent<SoundPlaylistManager>();
    }
    public void ChangeSkybox()
    {
        switch (HighLowSetting.qualityMode)
        {
            case QualityMode.HiFi:
                skybox.SetTexture("_Tex1", HighFirstImage);
                skybox.SetFloat("_Rotation1", HighFirstRotate);
                skybox.SetTexture("_Tex2", HighSecondImage);
                skybox.SetFloat("_Rotation2", HighSecondRotate);
                skybox.SetFloat("_BlendFactor", 0f);
                RenderSettings.skybox = skybox;
                StartCoroutine(BlendSkybox());
                break;

            case QualityMode.LowFi:
                skybox.SetTexture("_Tex1", LowFirstImage);
                skybox.SetFloat("_Rotation1", LowFirstRotate);
                skybox.SetTexture("_Tex2", LowSecondImage);
                skybox.SetFloat("_Rotation2", LowSecondRotate);
                skybox.SetFloat("_BlendFactor", 0f);
                RenderSettings.skybox = skybox;
                StartCoroutine(BlendSkybox());
                break;

            case QualityMode.NoSupport:
                break;
        }
    }
    IEnumerator BlendSkybox()
    {
        float timer = 0f;
        while (timer < transitionDuration)
        {
            float blend = easing.Evaluate(timer / transitionDuration);
            skybox.SetFloat("_BlendFactor", blend);
            timer += Time.deltaTime;
            yield return null;
        }
        skybox.SetFloat("_BlendFactor", 1f);
        switch (HighLowSetting.qualityMode)
        {
            case QualityMode.HiFi:
                skybox.SetTexture("_Tex1", HighSecondImage);
                skybox.SetFloat("_Rotation1", HighSecondRotate);
                break;

            case QualityMode.LowFi:
                skybox.SetTexture("_Tex1", LowSecondImage);
                skybox.SetFloat("_Rotation1", LowSecondRotate);
                break;

            case QualityMode.NoSupport:
                break;
        }
    }
    public void OnHover()
    {
        OnObjectHover?.Invoke(gameObject);
        if (!change)
        {
            change = true;
            ChangeSkybox();
            playlist.PlayNext(index, volume);
        }
    }
    public void Unhover()
    {
    }
}
