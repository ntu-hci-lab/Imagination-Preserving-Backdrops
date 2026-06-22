using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonUp : MonoBehaviour
{
    public MoveBar bar;
    private ButtonDown button;
    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<ButtonDown>();
    }
    public void Up()
    {
        if (button.isDragging)
        {
            bar.EndDrag();
            button.isDragging = false;
        }
    }
}
