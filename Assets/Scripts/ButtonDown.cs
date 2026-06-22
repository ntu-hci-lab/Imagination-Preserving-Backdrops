using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonDown : MonoBehaviour
{
    public MoveBar bar;
    public bool mainright;
    public GameObject lefthand;
    public GameObject righthand;
    public bool isDragging = false;
    public EyeTrackingRay lefteye;
    public EyeTrackingRay righteye;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void Down()
    {
        if (lefteye.seenBar && righteye.seenBar)
        {
            if (mainright)
            {
                bar.StartDrag(righthand.transform.position, righthand.transform.rotation);
                isDragging = true;
            }
            else
            {
                bar.StartDrag(lefthand.transform.position, lefthand.transform.rotation);
                isDragging = true;
            }
        }
    }
}
