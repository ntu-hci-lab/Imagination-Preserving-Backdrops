using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]

public class SceneChange : MonoBehaviour, EyeInteractable
{
    public TriggerBox box;
    private bool change = false;

    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;

    public void OnHover()
    {
        Debug.Log("hover");
        OnObjectHover?.Invoke(gameObject);
        if (!change)
        {
            Debug.Log("change");
            box.run = true;
            change = true;
        }
    }
    public void Unhover()
    {
    }
}
