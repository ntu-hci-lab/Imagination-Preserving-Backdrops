using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionCorrection : MonoBehaviour
{
    public Transform player;
    public Transform book;
    public Material skybox;
    private Vector3 BookPositionOffset = new Vector3(0f, -0.6f, 0.8f);
    private Vector3 BookRotationOffset = new Vector3(0f, 0f, -90f);
    public float positionLerpSpeed = 0f;   // 建議 8~12 做平滑
    public float rotationLerpSpeed = 0f;   // 建議 8~12 做平滑

    // Start is called before the first frame update
    void Start()
    {
        Vector3 desiredWorldPos = player.TransformPoint(BookPositionOffset);
        Quaternion desiredWorldRot = player.rotation * Quaternion.Euler(BookRotationOffset);
        Vector3 lockedEuler = desiredWorldRot.eulerAngles;
        lockedEuler.x = 130f;                 // 或用 NormalizeAngle(90f) 也行
        desiredWorldRot = Quaternion.Euler(lockedEuler);

        if (rotationLerpSpeed > 0f)
            book.rotation = Quaternion.Slerp(book.rotation, desiredWorldRot, 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime));
        else
            book.rotation = desiredWorldRot;
        // 位置
        if (positionLerpSpeed > 0f)
            book.position = Vector3.Lerp(book.position, desiredWorldPos, 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime));
        else
            book.position = desiredWorldPos;

        skybox.SetFloat("_RotationBase", NormalizeAngle(player.eulerAngles.y));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Vector3 desiredWorldPos = player.TransformPoint(BookPositionOffset);
            Quaternion desiredWorldRot = player.rotation * Quaternion.Euler(BookRotationOffset);
            Vector3 lockedEuler = desiredWorldRot.eulerAngles;
            lockedEuler.x = 110f;                 // 或用 NormalizeAngle(90f) 也行
            desiredWorldRot = Quaternion.Euler(lockedEuler);

            if (rotationLerpSpeed > 0f)
                book.rotation = Quaternion.Slerp(book.rotation, desiredWorldRot, 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime));
            else
                book.rotation = desiredWorldRot;

            // 位置
            if (positionLerpSpeed > 0f)
                book.position = Vector3.Lerp(book.position, desiredWorldPos, 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime));
            else
                book.position = desiredWorldPos;
                book.rotation = desiredWorldRot;

            skybox.SetFloat("_RotationBase", NormalizeAngle(player.eulerAngles.y));
        }
    }
    float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        return angle;
    }
}
