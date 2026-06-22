using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonHold : MonoBehaviour
{
    public MoveBar bar;
    public bool mainright;
    public GameObject lefthand;
    public GameObject righthand;
    private ButtonDown button;
    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<ButtonDown>();
    }
    public void Hold()
    {
        if (button.isDragging)
        {
            if (mainright)
            {
                bar.Drag(righthand.transform.position, righthand.transform.rotation);
            }
            else
            {
                bar.Drag(lefthand.transform.position, lefthand.transform.rotation);
            }
        }
    }
}
