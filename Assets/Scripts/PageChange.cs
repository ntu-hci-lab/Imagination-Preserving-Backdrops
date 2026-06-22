using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum QualityMode
{
    HiFi,
    LowFi,
    NoSupport
}
public class PageChange : MonoBehaviour
{
    public QualityMode qualityMode;
    public Material skybox;
    public Texture highfiImage;
    public float HighRotate = 0f;
    public Texture lowfiImage;
    public float LowRotate = 0f;
    public GameObject paper;
    public GameObject righteye;
    public GameObject lefteye;
    private EyeTrackingRay righteyeray;
    private EyeTrackingRay lefteyeray;
    public List<GameObject> pages;
    public int index = 0;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        righteyeray = righteye.GetComponent<EyeTrackingRay>();
        lefteyeray = lefteye.GetComponent<EyeTrackingRay>();
        pages[0].SetActive(true);
        switch (qualityMode)
        {
            case QualityMode.HiFi:
                skybox.SetTexture("_Tex1", highfiImage);
                skybox.SetFloat("_Rotation1", HighRotate);
                skybox.SetTexture("_Tex2", highfiImage);
                skybox.SetFloat("_Rotation2", HighRotate);
                skybox.SetFloat("_BlendFactor", 1f);
                skybox.SetFloat("_Opacity", 0f);
                break;

            case QualityMode.LowFi:
                skybox.SetTexture("_Tex1", lowfiImage);
                skybox.SetFloat("_Rotation1", LowRotate);
                skybox.SetTexture("_Tex2", lowfiImage);
                skybox.SetFloat("_Rotation2", LowRotate);
                skybox.SetFloat("_BlendFactor", 1f);
                skybox.SetFloat("_Opacity", 0f);
                break;

            case QualityMode.NoSupport:
                skybox.SetFloat("_Opacity", 0f);
                break;
        }
    }
    public void nextPage()
    {
        if (index == 0)
        {
            paper.SetActive(true);
        }
        if (index < pages.Count-1)
        {
            StartCoroutine(ChangePage(index + 1));
        }
    }
    public void previousPage()
    {
        if (index == 1)
        {
            paper.SetActive(false);
        }
        if (index > 0)
        {
            StartCoroutine(ChangePage(index - 1));
        }
    }
    private IEnumerator ChangePage(int newIndex)
    {
        righteyeray.isEyeTrackingEnabled = false;
        lefteyeray.isEyeTrackingEnabled = false;
        pages[index].SetActive(false);

        index = newIndex;
        pages[index].SetActive(true);

        yield return new WaitForSeconds(0.5f);


        yield return new WaitForSeconds(0.3f);

        righteyeray.isEyeTrackingEnabled = true;
        lefteyeray.isEyeTrackingEnabled = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetMouseButtonDown(1))
        {
            previousPage();
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.RightArrow) || Input.GetMouseButtonDown(0))
        {
            nextPage();
        }
    }
}
