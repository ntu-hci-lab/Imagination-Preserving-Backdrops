using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class FadeMixerGroup
{
    //控制聲音的淡出淡入
    public static IEnumerator StartFade(AudioMixer audioMixer, string exposedParam, float duration, float targetVolume)
    {
        float currentTime = 0;
        float currentVol;
        audioMixer.GetFloat(exposedParam, out currentVol);
        currentVol = Mathf.Pow(10, currentVol / 20);
        float targetValue = Mathf.Clamp(targetVolume, 0.0001f, 1);
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            float newVol = Mathf.Lerp(currentVol, targetValue, currentTime / duration);
            audioMixer.SetFloat(exposedParam, Mathf.Log10(newVol) * 20);
            yield return null;
        }
        yield break;
    }
}
public class SoundPlaylistManager : MonoBehaviour
{
    public string exposedParam1;
    public string exposedParam2;
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioMixer mix;
    public List<AudioClip> audioClips = new List<AudioClip>();
    public void PlayNext(int index, float volume)
    {
        if (index < 0 || index >= audioClips.Count) return;

        if (audioClips[index])
        {
            if (index == 0)
            {
                var clip = audioClips[index];
                audioSource1.clip = clip;
                audioSource1.Play();
                bgm_Control(mix, exposedParam1, 2f, volume);
            }
            else if(index % 2 == 0)
            {
                var clip = audioClips[index];
                audioSource1.clip = clip;
                audioSource1.Play();
                bgm_Control(mix, exposedParam1, 2f, volume);
                bgm_Control(mix, exposedParam2, 2f, 0.0001f);
                audioSource2.Stop();
            }
            else if(index % 2 == 1)
            {
                var clip = audioClips[index];
                audioSource2.clip = clip;
                audioSource2.Play();
                bgm_Control(mix, exposedParam2, 2f, volume);
                bgm_Control(mix, exposedParam1, 2f, 0.0001f);
                audioSource1.Stop();
            }
        }
        else
        {
            if (index % 2 == 0)
            {
                bgm_Control(mix, exposedParam1, 2f, 0.0001f);
                audioSource1.Stop();
            }
            else if (index % 2 == 1)
            {
                bgm_Control(mix, exposedParam2, 2f, 0.0001f);
                audioSource2.Stop();
            }
        }
    }
    public void bgm_Control(AudioMixer audioMixer, string exposedParameter, float duration, float targetVolume)
    {
        StartCoroutine(FadeMixerGroup.StartFade(audioMixer, exposedParameter, duration, targetVolume));
    }
}
