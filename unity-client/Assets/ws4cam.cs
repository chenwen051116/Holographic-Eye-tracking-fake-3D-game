using UnityEngine;
using WebSocketSharp;
using WebSocketSharp.Server;
using TMPro;

public class WebSocketForCamera : MonoBehaviour
{
    [Tooltip("监听的端口号")]
    public int port = 6789;
    
    [Tooltip("用于显示接收消息的UI文本")]
    public TMP_Text messageDisplayText;
    
    private WebSocketServer _server;
    private string _message = "";
    private bool _newMessage = false;
    private Vector3 _targetRotation;
    private bool _rotateFlag = false;
    [SerializeField] private float rotationSpeed = 5f;

    private void Start()
    {
        StartServer();
    }

    private void StartServer()
    {
        _server = new WebSocketServer(port);
        _server.AddWebSocketService<CameraWebSocketBehavior>("/", () => new CameraWebSocketBehavior(this));
        _server.Start();
        
        Debug.Log($"摄像头WebSocket服务器已启动，监听端口: {port}");
    }

    private void Update()
    {
        if (_newMessage && messageDisplayText != null)
        {
            messageDisplayText.text = _message;
            _newMessage = false;
        }
        
        if (_rotateFlag)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(_targetRotation),
                Time.deltaTime * rotationSpeed
            );
            
            if (Quaternion.Angle(transform.rotation, Quaternion.Euler(_targetRotation)) < 0.1f)
            {
                transform.rotation = Quaternion.Euler(_targetRotation);
                _rotateFlag = false;
            }
        }
    }

    public void SetTargetRotation(Vector3 rotation)
    {
        _targetRotation = rotation;
        _rotateFlag = true;
    }

    public void SetMessage(string message)
    {
        _message = message;
        _newMessage = true;
    }

    private void OnDestroy()
    {
        if (_server != null && _server.IsListening)
        {
            _server.Stop();
            Debug.Log("摄像头WebSocket服务器已停止");
        }
    }

    // 自定义摄像头WebSocket行为类
    private class CameraWebSocketBehavior : WebSocketBehavior
    {
        private WebSocketForCamera _parent;

        public CameraWebSocketBehavior(WebSocketForCamera parent)
        {
            _parent = parent;
        }

        protected override void OnMessage(MessageEventArgs e)
        {
            if (e.IsText)
            {
                Debug.Log($"收到摄像头控制消息: {e.Data}");
                _parent.SetMessage(e.Data);
                
                // 解析目标角度数据
                string[] parts = e.Data.Split(',');
                if (parts.Length >= 3)
                {
                    float x, y, z;
                    float.TryParse(parts[0], out x);
                    float.TryParse(parts[1], out y);
                    float.TryParse(parts[2], out z);
                    
                    _parent.SetTargetRotation(new Vector3(x, y, z));
                }
            }
        }

        protected override void OnOpen()
        {
            Debug.Log($"摄像头客户端连接来自: {Context.UserEndPoint}");
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Debug.Log($"摄像头客户端断开连接: {e.Reason}");
        }

        protected override void OnError(ErrorEventArgs e)
        {
            Debug.LogError($"摄像头WebSocket错误: {e.Message}");
        }
    }
}