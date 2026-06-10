using UnityEngine;

public class SimpleWave : MonoBehaviour
{
    public GameObject wavingHand; // 拖拽招手的部位到这里
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(DoWave());
        }
    }
    
    System.Collections.IEnumerator DoWave()
    {
        float duration = 1.0f; // 招手持续时间
        float speed = 5.0f; // 招手速度
        
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            // 简单的招手动作（上下旋转）
            wavingHand.transform.localRotation = Quaternion.Euler(Mathf.Sin(timer * speed) * 60f, 0, 0);
            yield return null;
        }
        
        // 重置旋转
        wavingHand.transform.localRotation = Quaternion.identity;
    }
}