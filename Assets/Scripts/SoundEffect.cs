using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class SoundEffect : MonoBehaviour, EyeInteractable
{
    private bool seen = false;
    public int index;
    public float volume = 1f;
    public GameObject Controller;
    private SoundPlaylistManager playlist;
    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;

    void Start()
    {
        playlist = Controller.GetComponent<SoundPlaylistManager>();
    }

    public void OnHover()
    {
        OnObjectHover?.Invoke(gameObject);
        if (!seen)
        {
            seen = true;
            playlist.PlayNext(index, volume);
        }
    }

    public void Unhover()
    {
    }
}
