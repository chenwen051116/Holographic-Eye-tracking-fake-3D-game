using UnityEngine;
using WebSocketSharp;
using WebSocketSharp.Server;
using TMPro;

public class WebSocketSharpServer : MonoBehaviour
{
    public FloatingTextManager textManager;
    public int port = 8080;
    
    private WebSocketServer _server;
    private static string _message = "";
    private static int _flag = 0;

    private void Start()
    {
        StartServer();
    }

    private void StartServer()
    {
        _server = new WebSocketServer(port);
        _server.AddWebSocketService<CustomWebSocketBehavior>("/");
        _server.Start();
        
        Debug.Log($"WebSocket服务器已启动，监听端口: {port}");
    }

    private void Update()
    {
        if (_flag == 1)
        {
            FloatingTextManager.ChangeFloatingTextContent("awa", _message);
            _flag = 0;
        }
    }

    private void OnDestroy()
    {
        if (_server != null && _server.IsListening)
        {
            _server.Stop();
            Debug.Log("WebSocket服务器已停止");
        }
    }

    // 自定义WebSocket行为类
    private class CustomWebSocketBehavior : WebSocketBehavior
    {
        protected override void OnMessage(MessageEventArgs e)
        {
            Debug.Log($"收到消息: {e.Data}");
            _message = e.Data;
            _flag = 1;
        }

        protected override void OnOpen()
        {
            Debug.Log($"客户端连接来自: {Context.UserEndPoint}");
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Debug.Log($"客户端断开连接: {e.Reason}");
        }

        protected override void OnError(ErrorEventArgs e)
        {
            Debug.LogError($"WebSocket错误: {e.Message}");
        }
    }
}