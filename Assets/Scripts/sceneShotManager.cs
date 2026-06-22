using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LightState
{
    public float intensity;
    public float range;
    public Color color;
    public Vector3 position;

    public bool isSpot;
    public float spotAngle;
    public Quaternion rotation;
}

[System.Serializable]
public class SceneShot
{
    public string sceneName = "第X幕";

    public List<LightState> lightStates = new List<LightState>();

    public Color materialEmissionColor; // 可選：仍支援材質
}

public class sceneShotManager : MonoBehaviour
{
    public List<Light> lightsToRecord = new List<Light>(); // 可自由編輯的燈光清單
    public Material materialA;

    public List<SceneShot> shots = new List<SceneShot>();

    public void CaptureCurrentScene(string sceneName)
    {
        if (lightsToRecord.Count == 0 || materialA == null)
        {
            Debug.LogWarning("請指定燈光與材質");
            return;
        }

        SceneShot newShot = new SceneShot();
        newShot.sceneName = sceneName;

        foreach (Light l in lightsToRecord)
        {
            if (l == null) continue;

            LightState state = new LightState
            {
                intensity = l.intensity,
                range = l.range,
                color = l.color,
                position = l.transform.position,
                isSpot = l.type == LightType.Spot
            };
            if(state.isSpot)
            {
                state.spotAngle = l.spotAngle;
                state.rotation = l.transform.rotation;
            }
            newShot.lightStates.Add(state);
        }

        // 記錄 emission
        if (!materialA.IsKeywordEnabled("_EMISSION"))
            materialA.EnableKeyword("_EMISSION");

        newShot.materialEmissionColor = materialA.GetColor("_EmissionColor");

        shots.Add(newShot);
    }

    public void ApplyScene(int index)
    {
        if (index < 0 || index >= shots.Count) return;

        SceneShot shot = shots[index];

        int count = Mathf.Min(lightsToRecord.Count, shot.lightStates.Count);
        for (int i = 0; i < count; i++)
        {
            Light l = lightsToRecord[i];
            LightState state = shot.lightStates[i];

            if (l == null) continue;

            l.intensity = state.intensity;
            l.range = state.range;
            l.color = state.color;
            l.transform.position = state.position;

            if (state.isSpot && l.type == LightType.Spot)
            {
                l.spotAngle = state.spotAngle;
                l.transform.rotation = state.rotation;
            }
        }

        // 套用 emission
        materialA.SetColor("_EmissionColor", shot.materialEmissionColor);
        materialA.EnableKeyword("_EMISSION");
    }
}
