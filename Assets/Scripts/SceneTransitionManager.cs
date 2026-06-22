using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransitionManager : MonoBehaviour
{
    public float transitionDuration = 2f;
    public AnimationCurve easing = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public IEnumerator Transition(SceneShot from, SceneShot to, List<Light> targetLights, Material materialA)
    {
        float timer = 0f;

        int count = Mathf.Min(targetLights.Count, to.lightStates.Count);

        // 儲存 from 狀態
        List<LightState> fromStates = new List<LightState>();
        for (int i = 0; i < count; i++)
        {
            Light l = targetLights[i];
            if (l == null) continue;

            fromStates.Add(new LightState
            {
                intensity = l.intensity,
                range = l.range,
                color = l.color,
                position = l.transform.position,
                isSpot = l.type == LightType.Spot,
                spotAngle = l.type == LightType.Spot ? l.spotAngle : 0,
                rotation = l.type == LightType.Spot ? l.transform.rotation : Quaternion.identity
            });
        }

        // 材質 emission 初始值
        Color fromEmission = materialA.GetColor("_EmissionColor");
        Color toEmission = to.materialEmissionColor;

        while (timer < transitionDuration)
        {
            float t = easing.Evaluate(timer / transitionDuration);

            for (int i = 0; i < count; i++)
            {
                Light l = targetLights[i];
                LightState fromL = fromStates[i];
                LightState toL = to.lightStates[i];

                if (l == null) continue;

                l.intensity = Mathf.Lerp(fromL.intensity, toL.intensity, t);
                l.range = Mathf.Lerp(fromL.range, toL.range, t);
                l.color = Color.Lerp(fromL.color, toL.color, t);
                l.transform.position = Vector3.Lerp(fromL.position, toL.position, t);

                if (l.type == LightType.Spot && toL.isSpot)
                {
                    l.spotAngle = Mathf.Lerp(fromL.spotAngle, toL.spotAngle, t);
                    l.transform.rotation = Quaternion.Slerp(fromL.rotation, toL.rotation, t);
                }
            }

            materialA.SetColor("_EmissionColor", Color.Lerp(fromEmission, toEmission, t));
            materialA.EnableKeyword("_EMISSION");

            timer += Time.deltaTime;
            yield return null;
        }

        // 最後強制設到目標值（避免數值誤差）
        for (int i = 0; i < count; i++)
        {
            Light l = targetLights[i];
            LightState toL = to.lightStates[i];

            if (l == null) continue;

            l.intensity = toL.intensity;
            l.range = toL.range;
            l.color = toL.color;
            l.transform.position = toL.position;

            if (l.type == LightType.Spot && toL.isSpot)
            {
                l.spotAngle = toL.spotAngle;
                l.transform.rotation = toL.rotation;
            }
        }

        materialA.SetColor("_EmissionColor", toEmission);
    }
}
