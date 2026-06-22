using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PresenterInputLegacy : MonoBehaviour
{
    public PageChange management;
    public MoveBar bar;
    public GameObject Pen;
    public ButtonDown buttonDown;
    public EyeTrackingRay lefteye;
    public EyeTrackingRay righteye;

    void Update()
    {
        foreach (var dev in InputSystem.devices)
        {
            foreach (var c in dev.allControls)
                if (c is ButtonControl b && b.wasPressedThisFrame)
                {
                    if (Input.GetKeyDown(KeyCode.PageDown) || Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        management.nextPage();
                    }
                    if (Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        management.previousPage();
                    }

                }
        }

    }
}
