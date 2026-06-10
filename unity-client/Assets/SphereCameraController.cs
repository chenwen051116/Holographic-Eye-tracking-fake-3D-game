using UnityEngine;

public class CameraFocus : MonoBehaviour
{
    public Vector3 focusPoint = new Vector3(7f, 104.4f, 10f);
    public float distance = 5f;

    void LateUpdate()  // 改为LateUpdate确保在旋转后执行
    {
        // 只调整位置，不覆盖旋转
        transform.position = focusPoint - transform.forward * distance;
    }
}