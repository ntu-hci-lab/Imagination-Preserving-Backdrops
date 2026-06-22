using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class MoveBar : MonoBehaviour, EyeInteractable
{
    private bool isDragging = false;
    private Vector3 offset;
    private Quaternion rotationOffset;
    public GameObject bar1;
    public GameObject bar2;
    public GameObject bar3;
    public GameObject book;

    [SerializeField]
    private UnityEvent<GameObject> OnObjectHover;

    [SerializeField]
    private Material OnHoverActiveMaterial;

    [SerializeField]
    private Material OnHoverInactiveMaterial;

    private MeshRenderer meshRenderer1;
    private MeshRenderer meshRenderer2;
    private MeshRenderer meshRenderer3;

    void Start()
    {
        meshRenderer1 = bar1.GetComponent<MeshRenderer>();
        meshRenderer2 = bar2.GetComponent<MeshRenderer>();
        meshRenderer3 = bar3.GetComponent<MeshRenderer>();
    }

    public void OnHover()
    {
        meshRenderer1.material = OnHoverActiveMaterial;
        meshRenderer2.material = OnHoverActiveMaterial;
        meshRenderer3.material = OnHoverActiveMaterial;
        OnObjectHover?.Invoke(gameObject);
    }

    public void Unhover()
    {
        if (!isDragging)
        {
            meshRenderer1.material = OnHoverInactiveMaterial;
            meshRenderer2.material = OnHoverInactiveMaterial;
            meshRenderer3.material = OnHoverInactiveMaterial;
        }
    }

    public void StartDrag(Vector3 handPosition, Quaternion handRotation)
    {
        isDragging = true;
        offset = book.transform.position - handPosition;
        rotationOffset = Quaternion.Inverse(handRotation) * book.transform.rotation;
    }

    public void Drag(Vector3 handPosition, Quaternion handRotation)
    {
        if (!isDragging) return;

        book.transform.position = handPosition + offset;
        book.transform.rotation = handRotation * rotationOffset;

    }

    public void EndDrag()
    {
        meshRenderer1.material = OnHoverInactiveMaterial;
        meshRenderer2.material = OnHoverInactiveMaterial;
        meshRenderer3.material = OnHoverInactiveMaterial;
        isDragging = false;
    }
}
