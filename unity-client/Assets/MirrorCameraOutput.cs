using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MirrorCameraEffect : MonoBehaviour
{
    private bool _isMirrored = false;

    // 外部调用切换镜像
    public void ToggleMirror()
    {
        _isMirrored = !_isMirrored;
    }

    // 渲染后处理
    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (_isMirrored)
        {
            // 上下翻转（Y轴镜像）
            Graphics.Blit(src, dest, new Vector2(1, -1), new Vector2(0, 1));
        }
        else
        {
            // 正常渲染
            Graphics.Blit(src, dest);
        }
    }
}