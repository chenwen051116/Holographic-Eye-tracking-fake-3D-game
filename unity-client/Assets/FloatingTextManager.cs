using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    /// <summary>
    /// 改变特定名称的浮空字的内容
    /// </summary>
    /// <param name="textName">要查找的浮空字名称</param>
    /// <param name="newContent">新的文本内容</param>
    public static void ChangeFloatingTextContent(string textName, string newContent)
    {
        // 查找场景中所有带有TextMesh或TextMeshPro组件的对象
        TextMesh[] textMeshes = FindObjectsOfType<TextMesh>();
        TMPro.TextMeshPro[] textMeshPros = FindObjectsOfType<TMPro.TextMeshPro>();

        bool textFound = false;
        
        // 检查TextMesh组件
        foreach (TextMesh textMesh in textMeshes)
        {
            if (textMesh.gameObject.name == textName)
            {
                textMesh.text = newContent;
                textFound = true;
                Debug.Log($"已更新TextMesh '{textName}'的内容为: {newContent}");
            }
        }
        
        // 检查TextMeshPro组件
        foreach (TMPro.TextMeshPro textMeshPro in textMeshPros)
        {
            if (textMeshPro.gameObject.name == textName)
            {
                textMeshPro.text = newContent;
                textFound = true;
                Debug.Log($"已更新TextMeshPro '{textName}'的内容为: {newContent}");
            }
        }
        
        if (!textFound)
        {
            Debug.LogWarning($"未找到名称为'{textName}'的浮空字对象");
        }
    }
}