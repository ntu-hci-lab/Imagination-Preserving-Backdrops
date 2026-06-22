using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeTrackingRay : MonoBehaviour
{
    [SerializeField] private float rayDistance = 1.0f;
    [SerializeField] private LayerMask layersToInclude;
    [SerializeField, Tooltip("LowFi 模式：眼睛離開目標超過此秒數才觸發場景隱藏")]
    private float lowFiLeaveGraceSeconds = 0.3f;

    private float lowFiOffTargetTimer = 0f;
    public bool isEyeTrackingEnabled = true;
    public PageChange management;
    public bool drawRay = false;
    public bool maineye = false;
    public bool seenBar = false;
    public GameObject cover;
    public GameObject hitMarker;
    public Material skybox_low;

    [SerializeField]
    private AnimationCurve appear = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField]
    private AnimationCurve erase = AnimationCurve.EaseInOut(0, 1, 1, 0);

    public float transitionDuration = 2f;
    private List<EyeInteractable> eyeInteractables = new List<EyeInteractable>();
    private EyeInteractable currentInteractable;
    public ButtonDown currentDraggable;
    public bool isTranceparency = true;
    public bool ischanging = false;
    private Vector3 dragOffset;
    void Start()
    {
    }
    void Update()
    {
        if (drawRay)
        {
            hitMarker.SetActive(true);
        }
        else
        {
            hitMarker.SetActive(false);
        }
        if (currentDraggable.isDragging)
        {
            return;
        }
        if (currentInteractable != null)
        {
            currentInteractable.Unhover();
            currentInteractable = null;
        }
        if (isEyeTrackingEnabled)
        {
            RaycastHit hit;
            Vector3 rayDirection = transform.forward;
            Debug.DrawRay(transform.position, transform.forward * rayDistance, Color.green);
            if (Physics.Raycast(transform.position, rayDirection, out hit, rayDistance, layersToInclude))
            {
                Unselect(); // 清除上一幀 hover
                if (hitMarker != null && drawRay)
                {
                    hitMarker.transform.position = new Vector3(hit.point.x, hit.point.y, hit.point.z);
                }
                var interactable = hit.transform.GetComponent<EyeInteractable>();
                if (interactable != null)
                {
                    currentInteractable = interactable;
                    currentInteractable.OnHover();
                    if (interactable is MoveBar moveBar)
                    {
                        seenBar = true;
                        switch (management.qualityMode)
                        {
                            case QualityMode.HiFi:
                                if (!cover.activeSelf && isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxOpacity());
                                }
                                else if(cover.activeSelf && !isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxTansparent());
                                }
                                break;

                            case QualityMode.LowFi:
                                if (cover.activeSelf && !isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxTansparent());
                                }
                                else if (!isTranceparency && maineye && !ischanging)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxTansparent());
                                }
                                break;

                            case QualityMode.NoSupport:
                                break;
                        }
                    }
                    else
                    {
                        lowFiOffTargetTimer = 0f;
                        seenBar = false;
                        switch (management.qualityMode)
                        {
                            case QualityMode.HiFi:
                                if (!cover.activeSelf && isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxOpacity());
                                }
                                else if (cover.activeSelf && !isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxTansparent());
                                }
                                break;

                            case QualityMode.LowFi:
                                if (!cover.activeSelf && isTranceparency && maineye && !ischanging)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxOpacity());
                                }
                                if (cover.activeSelf && !isTranceparency && !ischanging && maineye)
                                {
                                    ischanging = true;
                                    StartCoroutine(skyboxTansparent());
                                }
                                break;

                            case QualityMode.NoSupport:
                                break;
                        }
                    }
                    eyeInteractables.Add(interactable);
                }
            }
            else
            {
                lowFiOffTargetTimer += Time.deltaTime;
                Unselect(true);
                seenBar = false;
                switch (management.qualityMode)
                {
                    case QualityMode.HiFi:
                        if (!cover.activeSelf && isTranceparency && !ischanging && maineye)
                        {
                            ischanging = true;
                            StartCoroutine(skyboxOpacity());
                        }
                        else if (cover.activeSelf && !isTranceparency && !ischanging && maineye)
                        {
                            ischanging = true;
                            StartCoroutine(skyboxTansparent());
                        }
                        break;

                    case QualityMode.LowFi:
                        if (lowFiOffTargetTimer >= lowFiLeaveGraceSeconds)
                        {
                            Debug.Log(lowFiOffTargetTimer);
                            if (!isTranceparency && maineye && !ischanging)
                            {
                                ischanging = true;
                                StartCoroutine(skyboxTansparent());
                            }
                        }
                        break;

                    case QualityMode.NoSupport:
                        break;
                }
            }
        }
    }

    void Unselect(bool clear = false)
    {
        foreach (var interactable in eyeInteractables)
        {
            interactable.Unhover();
        }

        if (clear)
        {
            eyeInteractables.Clear();
            currentInteractable = null;
        }
    }
    IEnumerator skyboxTansparent()
    {
        float timer = 0f;
        while (timer < transitionDuration)
        {
            float transparency = erase.Evaluate(timer / transitionDuration);
            skybox_low.SetFloat("_Opacity", transparency);
            timer += Time.deltaTime;
            yield return null;
        }
        skybox_low.SetFloat("_Opacity", 0f);
        isTranceparency = true;
        ischanging = false;
    }
    IEnumerator skyboxOpacity()
    {
        float timer = 0f;
        while (timer < transitionDuration)
        {
            float transparency = appear.Evaluate(timer / transitionDuration);
            skybox_low.SetFloat("_Opacity", transparency);
            timer += Time.deltaTime;
            yield return null;
        }
        skybox_low.SetFloat("_Opacity", 1f);
        isTranceparency = false;
        ischanging = false;
    }
}
