using UnityEngine;
using NativeWebSocket;
using System.Threading.Tasks;

public class WebSocketClient : MonoBehaviour
{
    private int a = 0;
    string msg = "";
    private WebSocket websocket;
    private float reconnectTimer = 0f;
    private const float RECONNECT_INTERVAL = 5f; // 5秒重连间隔

    async void Start()
    {
        await ConnectWebSocket();
    }

    async Task ConnectWebSocket()
    {
        // 关闭现有连接（如果有）
        if (websocket != null && websocket.State == WebSocketState.Open)
        {
            await websocket.Close();
        }

        try
        {
            // 创建新的WebSocket连接
            websocket = new WebSocket("ws://localhost:12321");

            // 设置事件处理器
            websocket.OnOpen += () =>
            {
                Debug.Log("WebSocket连接成功!");
                reconnectTimer = 0f; // 重置重连计时器
            };

            websocket.OnError += (errorMsg) =>
            {
                Debug.LogError($"WebSocket错误: {errorMsg}");
                ScheduleReconnect();
            };

            websocket.OnClose += (closeCode) =>
            {
                Debug.LogWarning($"WebSocket关闭，代码: {closeCode}");
                ScheduleReconnect();
            };

            websocket.OnMessage += (bytes) =>
            {
                // 处理接收到的消息
                string message = System.Text.Encoding.UTF8.GetString(bytes);
                Debug.Log($"收到消息: {message}");
                a = 1;
                msg = message;
            };

            // 开始连接
            await websocket.Connect();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"连接异常: {e.Message}");
            ScheduleReconnect();
        }
    }

    void ScheduleReconnect()
    {
        reconnectTimer = RECONNECT_INTERVAL;
    }

    void Update()
    {
        if (a == 1)
        {
            FloatingTextManager.ChangeFloatingTextContent("awa", msg);
            a = 0;
        }
        // 处理WebSocket消息队列
        if (websocket != null && websocket.State == WebSocketState.Open)
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            websocket.DispatchMessageQueue();
#endif
        }

        // 处理重连逻辑
        if (reconnectTimer > 0)
        {
            reconnectTimer -= Time.deltaTime;
            if (reconnectTimer <= 0)
            {
                Debug.Log("尝试重新连接...");
                _ = ConnectWebSocket(); // 使用 discard operator 忽略警告
            }
        }
    }

    async void OnApplicationQuit()
    {
        if (websocket != null && websocket.State == WebSocketState.Open)
        {
            await websocket.Close();
        }
    }
}