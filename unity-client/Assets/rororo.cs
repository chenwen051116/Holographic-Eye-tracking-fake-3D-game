using UnityEngine;

public class CameraTiltedRotation : MonoBehaviour
{
    [Tooltip("旋转速度（度/秒）")]
    public float rotationSpeed = 36f;

    [Tooltip("旋转轴倾斜角度（度）")]
    public float tiltAngle = 45f;

    private Vector3 rotationAxis;
    private Vector3 focusPoint = new Vector3(7f, 104.4f, 10f);

    void Start()
    {
        // 计算旋转轴（绕Y轴倾斜45°）
        rotationAxis = Quaternion.Euler(tiltAngle, 0, 0) * Vector3.up;
        
        // 初始对准焦点
        transform.LookAt(focusPoint);
    }

    void Update()
    {
        // 绕自定义轴旋转
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.World);
    }
}