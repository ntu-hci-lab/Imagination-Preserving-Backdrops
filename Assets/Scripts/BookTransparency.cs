using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class BookTransparency : MonoBehaviour, EyeInteractable
{
    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnHover()
    {
        OnObjectHover?.Invoke(gameObject);
    }

    public void Unhover()
    {
    }
}
