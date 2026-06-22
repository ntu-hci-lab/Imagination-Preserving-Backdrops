using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class TestEyeTracking : MonoBehaviour, EyeInteractable
{
    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;

    [SerializeField]
    private Material OnHoverActiveMaterial;

    [SerializeField]
    private Material OnHoverInactiveMaterial;

    private MeshRenderer meshRenderer;
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void OnHover()
    {
        meshRenderer.material = OnHoverActiveMaterial;
        OnObjectHover?.Invoke(gameObject);
    }

    public void Unhover()
    {
        meshRenderer.material = OnHoverInactiveMaterial;
    }
}
