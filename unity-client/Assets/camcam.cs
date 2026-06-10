using System.Collections;
using UnityEngine;
using NativeWebSocket;

public class StrangeWebSocketAgent : MonoBehaviour
{
    int a = 0;
    float[] pos = new float[]{4.876f,96f,-0.415f};
    private WebSocket cosmicPipe;
    private readonly string starportAddr = "ws://localhost:12322";
    private readonly float quantumDelay = 5f;
    private bool shuttingDown = false;

    private Quaternion targetRotation;
    [SerializeField] private float rotationSpeed = 5f; // 可调整的旋转平滑速度


    // Unity 启动时调用
    async void Start()
    {
        targetRotation = transform.rotation;
        await NebulaBootUp();
    }

    // Unity 每帧调用
    void Update()
    {
        // 平滑旋转至目标角度
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
        if (a == 1)
        {
            targetRotation = Quaternion.Euler(pos[0], pos[1], pos[2]);
            a = 0;
        }
    #if !UNITY_WEBGL || UNITY_EDITOR
        cosmicPipe?.DispatchMessageQueue();
    #endif
    }

    // Unity 退出或页面关闭时调用
    async void OnApplicationQuit()
    {
        shuttingDown = true;
        if (cosmicPipe != null)
            await cosmicPipe.Close();
    }

    // “星云引擎”启动入口
    private async System.Threading.Tasks.Task NebulaBootUp()
    {
        cosmicPipe = new WebSocket(starportAddr);

        cosmicPipe.OnOpen += () => Debug.Log("🔗 星云通道已连通");
        cosmicPipe.OnError += e => Debug.LogError("🚨 星云通道错误: " + e);
        cosmicPipe.OnClose += code =>
        {
            Debug.LogWarning("🔒 星云通道已关闭: " + code);
            if (!shuttingDown) StartCoroutine(GravityReconnectLoop());
        };
        cosmicPipe.OnMessage += bytes =>
        {
            string msg = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("📡 接收宇宙信号: " + msg);
            string[] str = msg.Split(',');
            if (str[0] == "k")
            {
                for (int i = 1; i < str.Length; i++)
                {
                    pos[i - 1] = float.Parse(str[i]);
                    Debug.Log(pos[i - 1]);
                }
                a = 1;
            }
            
            // TODO: 在这里处理 msg
        };

        try
        {
            await cosmicPipe.Connect();
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("⚠️ 初始连接失败: " + ex.Message);
            if (!shuttingDown) StartCoroutine(GravityReconnectLoop());
        }
    }

    // “重力回环”——每隔 quantumDelay 秒重连一次
    private IEnumerator GravityReconnectLoop()
    {
        Debug.Log($"⏳ {quantumDelay}s 后尝试重启星云通道...");
        yield return new WaitForSeconds(quantumDelay);
        _ = NebulaBootUp();
    }
}