using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlasher : MonoBehaviour
{
    public Light target;
    public float frequency = 5f;
    public float minIntensity = 0f;
    public float maxIntensity = 1f;

    private bool flashing = false;

    public void StartFlashing()
    {
        flashing = true;
        StartCoroutine(FlashLoop());
    }

    public void StopFlashing()
    {
        flashing = false;
    }

    private IEnumerator FlashLoop()
    {
        while (flashing)
        {
            float t = (Mathf.Sin(Time.time * frequency * 2 * Mathf.PI) + 1) / 2;
            target.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
            yield return null;
        }
    }
}
