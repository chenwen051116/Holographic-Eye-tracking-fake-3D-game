using UnityEngine;

public class GlobalMirrorController : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleAllCamerasMirror();
        }
    }

    void ToggleAllCamerasMirror()
    {
        foreach (Camera cam in Camera.allCameras)
        {
            if (cam == null) continue;

            // 获取或添加镜像组件
            var mirrorEffect = cam.GetComponent<MirrorCameraEffect>();
            if (mirrorEffect == null)
            {
                mirrorEffect = cam.gameObject.AddComponent<MirrorCameraEffect>();
            }

            mirrorEffect.ToggleMirror();
        }
    }
}